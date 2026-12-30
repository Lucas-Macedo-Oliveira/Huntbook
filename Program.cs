using System.Security.Claims;
using System.Text.Json;
using System.Text.RegularExpressions;
using BountyTaskRubinot;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using MySqlConnector;

if (args.Contains("--selftest")) { HuntParser.SelfTest(); Chars.SelfTest(); Auth.SelfTest(); Console.WriteLine("selftest ok"); return; }

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5080"); // na hospedagem, um proxy com HTTPS fica na frente (X-Forwarded-*)
var dataDir = Path.Combine(builder.Environment.ContentRootPath, "data");
Directory.CreateDirectory(dataDir);

// Conexão: variável BTR_MYSQL ou data\mysql.conn (criado por tools\criar-banco.ps1).
var connFile = Path.Combine(dataDir, "mysql.conn");
Db.Conn = Environment.GetEnvironmentVariable("BTR_MYSQL") ?? (File.Exists(connFile) ? File.ReadAllText(connFile).Trim() : "");
if (Db.Conn == "") { Console.Error.WriteLine("Falta a conexão com o MySQL: rode tools\\criar-banco.ps1 (cria data\\mysql.conn)."); Environment.Exit(1); }
Db.Init();

var json = new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = false };
var gate = new object(); // uma gravação por vez: hunt + inventário do personagem mudam juntos
Db.ImportJson(dataDir, json);

// Comandos do admin pelo console.
if (args is ["--reset-senha", var rh]) { Console.WriteLine(Auth.ResetPassword(rh.TrimStart('@').ToLowerInvariant())); return; }
if (args is ["--ocultar-hunt", var hid]) { Console.WriteLine(Db.Exec("UPDATE hunts SET hidden=1 WHERE id=@id", ("@id", hid)) == 1 ? "Hunt oculta do Geral." : "Hunt não encontrada."); return; }

// Dados antigos sem dono ("local") só passam para uma conta com este código, mostrado aqui no console.
string? importCode = Db.Scalar("SELECT 1 FROM hunts WHERE owner_id='local' UNION SELECT 1 FROM characters WHERE owner_id='local' LIMIT 1") is null ? null : Auth.NewCode();
if (importCode != null) Console.WriteLine($"Código de importação dos dados antigos: {importCode}  (Perfil › Conta › Importar dados)");

builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(dataDir, "keys"))); // padrão seria %LOCALAPPDATA% (SSD)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.Cookie.Name = "btr";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Lax; // junto com o corpo JSON obrigatório, barra POST de outros sites
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // HTTPS na hospedagem → cookie Secure
    o.ExpireTimeSpan = TimeSpan.FromDays(30);
    o.SlidingExpiration = true;
    o.Events.OnRedirectToLogin = c => { c.Response.StatusCode = 401; return Task.CompletedTask; };
    o.Events.OnRedirectToAccessDenied = c => { c.Response.StatusCode = 403; return Task.CompletedTask; };
    // Trocar a senha ou "sair dos outros dispositivos" sobe o epoch: cookies antigos deixam de valer.
    o.Events.OnValidatePrincipal = async c =>
    {
        var uid = c.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        var cur = uid == null ? null : Db.Scalar("SELECT epoch FROM users WHERE id=@id", ("@id", uid));
        if (cur?.ToString() != c.Principal?.FindFirstValue("epoch")) { c.RejectPrincipal(); await c.HttpContext.SignOutAsync(); }
    };
});
builder.Services.AddAuthorization();
builder.Services.Configure<ForwardedHeadersOptions>(o => o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto);
builder.Services.AddResponseCompression(o => o.EnableForHttps = true); // index.html tem ~500 KB: pelo túnel, sem compressão, a página demora a abrir
var app = builder.Build();
app.UseForwardedHeaders(); // confia só em proxy local (padrão do ASP.NET)
// validador da mineração: ferramenta só do dono; pelo túnel ou pela hospedagem não existe
app.Use(async (ctx, next) => { if (ctx.Request.Path.Value?.StartsWith("/validar", StringComparison.OrdinalIgnoreCase) == true && !Casa(ctx)) { ctx.Response.StatusCode = 404; return; } await next(); });
app.UseWhen(c => !c.Request.Path.StartsWithSegments("/api"), a => a.UseResponseCompression()); // só arquivos do site: resposta de API com dado da conta não é comprimida (BREACH)
app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    // html/css/js revalidam a cada carga (304 barato): sem isso o Chrome pode usar um css antigo depois de uma mudança
    OnPrepareResponse = c => { if (c.File.Name.EndsWith(".html") || c.File.Name.EndsWith(".css") || c.File.Name.EndsWith(".js")) c.Context.Response.Headers.CacheControl = "no-cache";
        else if (c.File.Name.EndsWith(".webp") || c.File.Name.EndsWith(".png")) c.Context.Response.Headers.CacheControl = "public, max-age=86400"; } // imagens: 1 dia sem perguntar (cada pergunta pelo túnel custa ~1 s)
});
app.UseAuthentication();
app.UseAuthorization();

string[] preyBonuses = ["Damage Boost", "Damage Reduction", "Bonus XP", "Improved Loot"];
string[] difficulties = ["Beginner", "Adept", "Expert", "Master"];
string[] rarities = ["Normal", "Silver", "Gold", "Platinum"];
string[] vocations = ["Knight", "Paladin", "Sorcerer", "Druid", "Monk"];
// looktypes de personagem que o site sabe desenhar (gerado por tools/outfits-build.py)
var outfitIndex = Path.Combine(app.Environment.WebRootPath, "outfits", "index.json");
var outfitTypes = File.Exists(outfitIndex)
    ? System.Text.Json.JsonDocument.Parse(File.ReadAllText(outfitIndex)).RootElement.EnumerateArray().Select(o => o.GetProperty("t").GetInt32()).ToHashSet()
    : [];
// charms que o jogo tem (wwwroot/charms.json); o personagem guarda nome → nível 1–3
var charmNames = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(app.Environment.WebRootPath, "charms.json"))).RootElement
    .EnumerateObject().Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
var loginLim = new Limiter(5, TimeSpan.FromMinutes(15));
var signupLim = new Limiter(5, TimeSpan.FromDays(1));
var importLim = new Limiter(5, TimeSpan.FromHours(1));

string Me(HttpContext ctx) => ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!;
string Ip(HttpContext ctx) => ctx.Connection.RemoteIpAddress?.ToString() ?? "?";
// Esta máquina (o dono testando em localhost) não entra no limite de contas por rede. Pedido via proxy da hospedagem nunca é "casa":
// o proxy manda X-Forwarded-For e o UseForwardedHeaders troca o IP pelo do cliente (o cabeçalho original fica em X-Original-For).
// shortcut: túnel que não manda X-Forwarded-For não é "casa" (pelo Host), mas todos os visitantes dividem o mesmo IP no limite de cadastro.
bool Casa(HttpContext ctx) => ctx.Connection.RemoteIpAddress is { } a && System.Net.IPAddress.IsLoopback(a)
    && !ctx.Request.Headers.ContainsKey("X-Forwarded-For") && !ctx.Request.Headers.ContainsKey("X-Original-For")
    && !ctx.Request.Headers.ContainsKey("CF-Connecting-IP") // túnel do Cloudflare (cloudflared liga de localhost): nunca é "casa"
    && !ctx.Request.Headers.ContainsKey("Tailscale-Funnel-Request") // Tailscale Funnel
    && ctx.Request.Host.Host is "localhost" or "127.0.0.1" or "[::1]" or "::1"; // túnel que não manda cabeçalho chega com o nome público (ex.: *.ts.net)
IResult Err(int code, string msg, object? extra = null) => Results.Json(new { error = msg, extra }, statusCode: code);
async Task SignIn(HttpContext ctx, string uid, int epoch, bool persist) =>
    await ctx.SignInAsync(new ClaimsPrincipal(new ClaimsIdentity([new(ClaimTypes.NameIdentifier, uid), new("epoch", epoch.ToString())], CookieAuthenticationDefaults.AuthenticationScheme)),
        new AuthenticationProperties { IsPersistent = persist });
async Task<bool> Persistent(HttpContext ctx) => (await ctx.AuthenticateAsync()).Properties?.IsPersistent ?? false;

Hunt ReadHunt(MySqlDataReader r) => JsonSerializer.Deserialize<Hunt>(r.GetString("data"), json)! with
    { OwnerId = r.GetString("owner_id"), Public = r.GetBoolean("is_public"), Owner = r.IsDBNull(r.GetOrdinal("handle")) ? null : r.GetString("handle") };
const string HuntSql = "SELECT h.data, h.owner_id, h.is_public, u.handle FROM hunts h LEFT JOIN users u ON u.id = h.owner_id ";
List<PlayerCharacter> MyChars(string me) => Db.Query("SELECT data FROM characters WHERE owner_id=@me", r => JsonSerializer.Deserialize<PlayerCharacter>(r.GetString(0), json)!, ("@me", me));

/* ---------- contas ---------- */
object MeInfo(string uid) => Db.Query("SELECT handle, created_at, default_public, seen_hint, temp_pass FROM users WHERE id=@id", r => new
{
    id = uid, handle = r.GetString(0), createdAt = r.GetDateTime(1), defaultPublic = r.GetBoolean(2), seenHint = r.GetBoolean(3), tempPass = r.GetBoolean(4), canImport = importCode != null,
    hunts = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM hunts WHERE owner_id=@id", ("@id", uid))),
    publicHunts = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM hunts WHERE owner_id=@id AND is_public=1", ("@id", uid))),
}, ("@id", uid)).FirstOrDefault()!;

app.MapGet("/api/me", (HttpContext ctx) => ctx.User.Identity?.IsAuthenticated == true ? Results.Ok(MeInfo(Me(ctx))) : Results.Ok((object?)null));

app.MapGet("/api/auth/check", (string handle) => Results.Ok(new { error = Auth.HandleError(handle) ?? (Db.Scalar("SELECT 1 FROM users WHERE handle=@h", ("@h", handle)) != null ? $"@{handle} já existe." : null) }));

app.MapPost("/api/auth/login", async (HttpContext ctx, LoginReq req) =>
{
    var h = (req.Handle ?? "").Trim().TrimStart('@').ToLowerInvariant();
    var until = new[] { loginLim.Blocked("h:" + h), loginLim.Blocked("ip:" + Ip(ctx)) }.Max();
    if (until != null) return Err(429, "Muitas tentativas.", new { until });
    var u = Db.Query("SELECT id, pass_hash, epoch FROM users WHERE handle=@h", r => (id: r.GetString(0), hash: r.GetString(1), epoch: r.GetInt32(2)), ("@h", h)).FirstOrDefault();
    if (!Auth.Verify(req.Password ?? "", u.hash)) // sem conta também gasta o hash: o tempo não revela se o @handle existe
    {
        loginLim.Hit("h:" + h); loginLim.Hit("ip:" + Ip(ctx));
        return Err(401, "@handle ou senha incorretos.");
    }
    loginLim.Clear("h:" + h);
    await SignIn(ctx, u.id, u.epoch, req.Remember);
    return Results.Ok(MeInfo(u.id));
});

app.MapPost("/api/auth/signup", async (HttpContext ctx, SignupReq req) =>
{
    if (!string.IsNullOrEmpty(req.Website)) return Err(400, "Não foi possível criar a conta."); // campo-isca: só robô preenche
    if (!Casa(ctx) && signupLim.Blocked("su:" + Ip(ctx)) != null) return Err(429, "Muitas contas criadas desta rede hoje. Tente amanhã.");
    var h = (req.Handle ?? "").Trim().TrimStart('@').ToLowerInvariant();
    if (Auth.HandleError(h) is { } he) return Err(400, he, new { field = "handle" });
    if (Auth.PasswordError(req.Password ?? "", h) is { } pe) return Err(400, pe, new { field = "password" });
    var id = Guid.NewGuid().ToString();
    try { Db.Exec("INSERT INTO users (id, handle, pass_hash, created_at) VALUES (@id, @h, @p, @t)", ("@id", id), ("@h", h), ("@p", Auth.Hash(req.Password!)), ("@t", DateTime.Now)); }
    catch (MySqlException e) when (e.ErrorCode == MySqlErrorCode.DuplicateKeyEntry) { return Err(409, $"@{h} já existe.", new { field = "handle" }); }
    if (!Casa(ctx)) signupLim.Hit("su:" + Ip(ctx));
    await SignIn(ctx, id, 0, true);
    return Results.Ok(MeInfo(id));
});

app.MapPost("/api/auth/logout", async (HttpContext ctx) => { await ctx.SignOutAsync(); return Results.NoContent(); });

var acc = app.MapGroup("/api/me").RequireAuthorization();
acc.MapPut("/prefs", (HttpContext ctx, PrefsReq p) =>
{
    if (p.DefaultPublic is { } dp) Db.Exec("UPDATE users SET default_public=@v WHERE id=@id", ("@v", dp), ("@id", Me(ctx)));
    if (p.SeenHint == true) Db.Exec("UPDATE users SET seen_hint=1 WHERE id=@id", ("@id", Me(ctx)));
    return Results.Ok(MeInfo(Me(ctx)));
});
acc.MapPost("/password", async (HttpContext ctx, PasswordReq p) =>
{
    var (handle, hash, temp) = Db.Query("SELECT handle, pass_hash, temp_pass FROM users WHERE id=@id", r => (r.GetString(0), r.GetString(1), r.GetBoolean(2)), ("@id", Me(ctx))).First();
    if (loginLim.Blocked("pw:" + Me(ctx)) is { } until) return Err(429, "Muitas tentativas.", new { until });
    if (!Auth.Verify(p.Current ?? "", hash)) { loginLim.Hit("pw:" + Me(ctx)); return Err(400, "Senha atual incorreta.", new { field = "current" }); }
    if (Auth.PasswordError(p.Next ?? "", handle) is { } pe) return Err(400, pe, new { field = "next" });
    Db.Exec("UPDATE users SET pass_hash=@p, temp_pass=0, epoch=epoch+1 WHERE id=@id", ("@p", Auth.Hash(p.Next!)), ("@id", Me(ctx)));
    await SignIn(ctx, Me(ctx), Convert.ToInt32(Db.Scalar("SELECT epoch FROM users WHERE id=@id", ("@id", Me(ctx)))), await Persistent(ctx));
    return Results.Ok(MeInfo(Me(ctx)));
});
acc.MapPost("/logout-others", async (HttpContext ctx) =>
{
    Db.Exec("UPDATE users SET epoch=epoch+1 WHERE id=@id", ("@id", Me(ctx)));
    await SignIn(ctx, Me(ctx), Convert.ToInt32(Db.Scalar("SELECT epoch FROM users WHERE id=@id", ("@id", Me(ctx)))), await Persistent(ctx));
    return Results.NoContent();
});
acc.MapPost("/import", (HttpContext ctx, CodeReq p) =>
{
    if (importLim.Blocked("imp:" + Me(ctx)) != null) return Err(429, "Muitas tentativas. Tente de novo em 1 hora.");
    if (importCode == null || !string.Equals((p.Code ?? "").Trim(), importCode, StringComparison.OrdinalIgnoreCase)) { importLim.Hit("imp:" + Me(ctx)); return Err(400, "Código inválido."); }
    int nh, nc;
    lock (gate)
    {
        nh = Db.Exec("UPDATE hunts SET owner_id=@me, is_public=0 WHERE owner_id='local'", ("@me", Me(ctx)));
        nc = Db.Exec("UPDATE characters SET owner_id=@me, data=JSON_SET(data, '$.ownerId', @me) WHERE owner_id='local'", ("@me", Me(ctx)));
        Db.Exec("UPDATE IGNORE presets SET owner_id=@me WHERE owner_id='local'", ("@me", Me(ctx))); // preset de mesmo nome: fica o da conta
        importCode = null; // uso único
    }
    return Results.Ok(new { hunts = nh, characters = nc });
});
acc.MapPost("/delete", async (HttpContext ctx, CodeReq p) =>
{
    var handle = (string)Db.Scalar("SELECT handle FROM users WHERE id=@id", ("@id", Me(ctx)))!;
    if ((p.Code ?? "").Trim().TrimStart('@').ToLowerInvariant() != handle) return Err(400, $"Digite @{handle} para confirmar.");
    lock (gate) foreach (var t in new[] { "hunts", "characters", "presets" }) Db.Exec($"DELETE FROM {t} WHERE owner_id=@id", ("@id", Me(ctx)));
    Db.Exec("DELETE FROM users WHERE id=@id", ("@id", Me(ctx)));
    await ctx.SignOutAsync();
    return Results.NoContent();
});

/* ---------- validação (igual a antes do login) ---------- */
// Valida e limpa um personagem vindo do cliente. Retorna erro ou null.
string? CleanChar(PlayerCharacter c, string owner, out PlayerCharacter clean)
{
    clean = c;
    var name = c.Name?.Trim() ?? "";
    if (name.Length == 0) return "Digite o nome.";
    if (name.Length > 30 || c.World?.Trim().Length > 30) return "Nome ou mundo longo demais.";
    if (c.Level is < 1 or > 5000) return "Level de 1 a 5.000.";
    if (c.Vocation is { } v && !vocations.Contains(v)) return "Vocação inválida.";
    var allowed = Chars.SkillsOf(c.Vocation);
    var skills = (c.Skills ?? []).Where(k => allowed.Contains(k.Key)).ToDictionary(k => k.Key, k => k.Value); // skill de outra vocação some
    if (skills.Values.Any(x => x is < 0 or > 999)) return "Skills: de 0 a 999.";
    var items = (c.Items ?? []).Where(i => !string.IsNullOrWhiteSpace(i.Name)).Select(i => i with { Name = i.Name.Trim() }).ToList();
    if (items.Count > 2000) return "Inventário com itens demais.";
    if (items.Any(i => i.Name.Length > 60)) return "Nome de item longo demais.";
    if (items.Any(i => i.Count is < 1 or > 100000)) return "Quantidade: de 1 a 100.000.";
    if (items.Any(i => i.Tier is < 0 or > 10)) return "Tier do item deve estar entre 0 e 10.";
    if (items.Any(i => i.Place is not ("equipped" or "bank"))) return "Local do item inválido.";
    if (c.Outfit is { } of)
    {
        if (!outfitTypes.Contains(of.Type)) return "Outfit inválido.";
        if (of.Addons is < 0 or > 3 || new[] { of.Head, of.Body, of.Legs, of.Feet }.Any(x => x is < 0 or > 132)) return "Cores ou addons do outfit inválidos.";
    }
    if (c.Charms is { } ch && ch.Any(k => !charmNames.Contains(k.Key) || k.Value is < 1 or > 3)) return "Charm inválido ou nível fora de 1 a 3.";
    var world = string.IsNullOrWhiteSpace(c.World) ? null : c.World.Trim();
    clean = c with { Name = name, World = world, Skills = skills, Items = items, OwnerId = owner };
    return null;
}

// Task Board: até 5 preferidas e 5 indesejadas, sem repetir nem estar nas duas; talismã de 0 a 100%.
string? CleanBounty(CharBounty? b, out CharBounty? clean)
{
    clean = null; if (b is null) return null;
    if (b.Difficulty is not null && !difficulties.Contains(b.Difficulty)) return "Dificuldade inválida.";
    static List<string> L(List<string>? x) => (x ?? []).Select(n => (n ?? "").Trim()).Where(n => n.Length > 0).DistinctBy(n => n.ToLowerInvariant()).ToList();
    var pref = L(b.Preferred); var unw = L(b.Unwanted);
    if (pref.Count > 5 || unw.Count > 5) return "Até 5 preferidas e 5 indesejadas.";
    if (pref.Concat(unw).Any(n => n.Length > 60)) return "Nome de criatura longo demais.";
    if (pref.Any(n => unw.Contains(n, StringComparer.OrdinalIgnoreCase))) return "Uma criatura não pode estar nas preferidas e nas indesejadas.";
    if (b.Talisman is { } t && new[] { t.DamagePct, t.LifeLeechPct, t.MoreLootPct, t.BestiaryPct }.Any(p => p is < 0 or > 100 || double.IsNaN(p))) return "Bônus do talismã devem estar entre 0 e 100%.";
    clean = b with { Preferred = pref, Unwanted = unw };
    return null;
}

// Remove linhas vazias e valida tier/imbuements. Retorna erro ou null.
string? CleanGear(List<GearItem>? gear, out List<GearItem> clean)
{
    clean = (gear ?? []).Where(g => !string.IsNullOrWhiteSpace(g.Name))
        .Select(g => g with { Name = g.Name.Trim(), Imbuements = g.Imbuements?.Where(i => !string.IsNullOrWhiteSpace(i)).Select(i => i.Trim()).ToList(),
            Perks = g.Perks?.Select(x => x with { Text = string.IsNullOrWhiteSpace(x.Text) ? null : x.Text.Trim() }).ToList() })
        .ToList();
    if (clean.Any(g => g.Tier is < 0 or > 10)) return "Tier do item deve estar entre 0 e 10.";
    if (clean.Any(g => g.Imbuements?.Count > 3)) return "Um item tem no máximo 3 imbuements.";
    if (clean.Any(g => g.ProficiencyLevel is < 0 or > 9)) return "Nível de proficiency vai de 0 a 9.";
    foreach (var g in clean.Where(g => g.Perks is { Count: > 0 }))
    {
        var pk = g.Perks!;
        if (pk.Count > 7 || pk.Any(x => x.Level is < 1 or > 7) || pk.GroupBy(x => x.Level).Any(x => x.Count() > 1)) return "Perks: um por nível, do 1 ao 7.";
        if (pk.Any(x => x.Text?.Length > 200)) return "Texto de perk longo demais.";
        if (pk.Count(x => x.Shaped) > 2) return "Perk Shaping vale para no máximo 2 níveis.";
        if (pk.Any(x => x.Rank is < 0 or > 10)) return "Rank do Perk Shaping vai de 0 a 10.";
        if (g.ProficiencyLevel is { } lv && pk.Any(x => x.Text != null && x.Level > lv)) return "Há perk acima do nível de proficiency da arma.";
    }
    string[] slots = ["head", "neck", "armor", "weapon", "offhand", "legs", "feet", "ring", "extra"];
    if (clean.Any(g => g.Slot != null && !slots.Contains(g.Slot))) return "Slot de equipamento inválido.";
    if (clean.Where(g => g.Slot != null).GroupBy(g => g.Slot).Any(s => s.Count() > 1)) return "Cada slot aceita só um item.";
    return null;
}

/* ---------- hunts ---------- */
// Minhas: todas as minhas (públicas e particulares). Geral: as públicas de todos, menos as ocultas pelo admin.
app.MapGet("/api/hunts", (HttpContext ctx) => ctx.User.Identity?.IsAuthenticated == true
    ? Db.Query(HuntSql + "WHERE h.owner_id=@me ORDER BY h.saved_at DESC", ReadHunt, ("@me", Me(ctx))) : []);
// shortcut: devolve todas as públicas de uma vez; paginar quando o Geral passar de alguns milhares de hunts.
app.MapGet("/api/hunts/public", () => Db.Query(HuntSql + "WHERE h.is_public=1 AND h.hidden=0 AND h.owner_id<>'local' ORDER BY h.saved_at DESC", ReadHunt));

// Busca de companheiros: só logado, prefixo do nome (sem acento) ou "@dono"; só personagens com Busca (ou conta pública). Nada de skills/itens.
// shortcut: lê todos os personagens a cada busca; criar índice/coluna de nome quando passar de alguns milhares.
var buscas = new System.Collections.Concurrent.ConcurrentDictionary<string, (DateTime t, int n)>();
static string Fold(string s) => new string(s.Normalize(System.Text.NormalizationForm.FormD).Where(ch => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch) != System.Globalization.UnicodeCategory.NonSpacingMark).ToArray()).ToLowerInvariant();
app.MapGet("/api/characters/search", (HttpContext ctx, string? q) =>
{
    var me = Me(ctx); var now = DateTime.UtcNow;
    var rl = buscas.AddOrUpdate(me, (now, 1), (_, o) => now - o.t > TimeSpan.FromMinutes(1) ? (now, 1) : (o.t, o.n + 1));
    if (rl.n > 60) return Results.StatusCode(429);
    q = (q ?? "").Trim(); var byOwner = q.StartsWith('@'); var k = Fold(byOwner ? q[1..] : q);
    if (k.Length < 2) return Results.Ok(Array.Empty<object>());
    var res = Db.Query("SELECT c.data, c.owner_id, u.handle, u.default_public FROM characters c JOIN users u ON u.id=c.owner_id WHERE c.owner_id<>'local'", r =>
        (pc: JsonSerializer.Deserialize<PlayerCharacter>(r.GetString(0), json)!, owner: r.GetString(1), handle: r.GetString(2), dp: r.GetBoolean(3)))
        .Where(x => x.owner == me || (x.pc.Busca ?? x.dp))
        .Where(x => byOwner ? Fold(x.handle).StartsWith(k) : Fold(x.pc.Name).StartsWith(k))
        .OrderBy(x => x.owner == me).ThenBy(x => x.pc.Name).Take(8)
        .Select(x => new { id = x.pc.Id, name = x.pc.Name, vocation = x.pc.Vocation, level = x.pc.Level, world = x.pc.World, owner = x.handle, mine = x.owner == me });
    return Results.Ok(res);
}).RequireAuthorization();

// Hunts em que um personagem meu foi marcado (e não recusou): Marcações do Perfil, Histórico (vinculadas) e ver hunt particular.
List<Hunt> Marcadas(string me)
{
    var ids = MyChars(me).Select(c => c.Id).ToHashSet();
    if (ids.Count == 0) return [];
    var like = string.Join(" OR ", ids.Select((_, i) => $"h.data LIKE @c{i}"));
    var args = ids.Select((id, i) => ($"@c{i}", (object?)$"%{id}%")).Prepend(("@me", (object?)me)).ToArray();
    return Db.Query(HuntSql + $"WHERE h.owner_id<>@me AND h.hidden=0 AND ({like}) ORDER BY h.saved_at DESC", ReadHunt, args)
        .Where(h => h.Companheiros?.Any(x => x.CharId is { } c && ids.Contains(c) && x.Status != "recusado") == true).ToList();
}
app.MapGet("/api/marcacoes", (HttpContext ctx) => Marcadas(Me(ctx))).RequireAuthorization();
// Respostas dos validadores (validar.html / validar-fotos.html): ficam no navegador; este botão as grava em data/mineracao para o Claude ler.
// Só aceita pedido da própria máquina e no máximo 512 KB.
app.MapPost("/api/validar/{nome}", async (string nome, HttpContext ctx) => {
    if (!Casa(ctx)) return Results.Forbid();
    if (nome is not ("mineracao" or "fotos")) return Results.NotFound();
    using var ms = new MemoryStream(); await ctx.Request.Body.CopyToAsync(ms);
    if (ms.Length > 512 * 1024) return Results.BadRequest("Grande demais.");
    try { System.Text.Json.JsonDocument.Parse(ms.ToArray()); } catch { return Results.BadRequest("JSON inválido."); }
    var dir = Path.Combine(dataDir, "mineracao"); Directory.CreateDirectory(dir);
    await File.WriteAllBytesAsync(Path.Combine(dir, $"respostas-{nome}.json"), ms.ToArray());
    return Results.Ok(new { salvo = true });
});
// Responder: Participei (com ou sem pôr no perfil) ou Não participei. Recusar tira o vínculo: o chip do dono fica só com o nome.
app.MapPost("/api/marcacoes/{id:guid}", (HttpContext ctx, Guid id, MarcacaoReq m) =>
{
    var me = Me(ctx);
    if (m.Skill is < 0 or > 200) return Results.BadRequest("Skill inválida.");
    lock (gate)
    {
        var pc = MyChars(me).Find(c => c.Id == m.CharId); if (pc is null) return Results.NotFound("Personagem não encontrado.");
        var h = Db.Query(HuntSql + "WHERE h.id=@id", ReadHunt, ("@id", id.ToString())).FirstOrDefault();
        var i = h?.Companheiros?.FindIndex(x => x.CharId == m.CharId) ?? -1;
        if (h is null || i < 0) return Results.NotFound("Esta marcação não existe mais.");
        var x = h.Companheiros![i];
        var sk = SkillDe(pc.Vocation) is { } sn ? new SkillVal(sn, m.Skill) : null;
        h.Companheiros[i] = m.Participou ? x with { Status = "confirmado", NoPerfil = m.Perfil, Skill = m.Skill is null ? x.Skill : sk }
            : x with { CharId = null, Status = "recusado", NoPerfil = null, Dono = null, Skill = null };
        Db.Exec("UPDATE hunts SET data=@d WHERE id=@id", ("@d", JsonSerializer.Serialize(h with { Public = null, Owner = null }, json)), ("@id", id.ToString()));
        return Results.Ok(h.Companheiros[i]);
    }
}).RequireAuthorization();
static string? SkillDe(string? voc) => voc switch { "Knight" => "Shielding", "Paladin" => "Distance", "Sorcerer" or "Druid" => "Magic level", "Monk" => "Fist", _ => null };

// POST /api/hunts cria; POST /api/hunts/{id} edita (mesma validação; mantém id e data da hunt).
app.MapPost("/api/hunts", (HttpContext ctx, SaveRequest req) => SaveHunt(Me(ctx), req, null)).RequireAuthorization();
app.MapPost("/api/hunts/{id:guid}", (HttpContext ctx, Guid id, SaveRequest req) => SaveHunt(Me(ctx), req, id)).RequireAuthorization();
IResult SaveHunt(string me, SaveRequest req, Guid? editId)
{
    var b = req.Bounty;
    if (string.IsNullOrWhiteSpace(req.AnalyzerText)) return Results.BadRequest("Cole o texto do Hunt Analyzer.");
    // Bounty null = hunt sem Bounty Task: sem criatura da task, talismã, recompensas nem "XP no analyzer" (FATOS-RUBINOT #13, #18, #48).
    if (b is not null)
    {
        if (string.IsNullOrWhiteSpace(b.Creature)) return Results.BadRequest("Informe a criatura da Bounty Task.");
        double[] pcts = [b.DamagePct, b.LifeLeechPct, b.MoreLootPct, b.BestiaryPct];
        if (pcts.Any(p => p < 0 || p > 100)) return Results.BadRequest("Bônus do talismã devem estar entre 0 e 100%.");
        if (b.Kills < 0) return Results.BadRequest("Número de abates inválido.");
        if (b.Difficulty is not null && !difficulties.Contains(b.Difficulty)) return Results.BadRequest("Dificuldade inválida.");
        if (b.Rarity is not null && !rarities.Contains(b.Rarity)) return Results.BadRequest("Raridade inválida.");
        if (b.KillsRequired is < 1 or > 10000) return Results.BadRequest("Kills pedidos pela task: de 1 a 10.000.");
        if (b.XpReward < 0 || b.BountyPoints < 0 || b.EliteBountyPoints < 0 || b.ForgeDust < 0) return Results.BadRequest("Recompensas não podem ser negativas.");
    }
    var ch = req.Character;
    if (ch?.Level is < 1 or > 5000) return Results.BadRequest("Level deve estar entre 1 e 5.000.");
    if (ch?.Vocation is { } voc && !vocations.Contains(voc)) return Results.BadRequest("Vocação inválida.");
    if (ch?.Name is { Length: > 30 } || ch?.World is { Length: > 30 }) return Results.BadRequest("Nome ou mundo do personagem longo demais.");
    var inst = req.Instance;
    if (inst?.PercentInstanced is < 0 or > 100) return Results.BadRequest("% instanciado deve estar entre 0 e 100.");
    if (inst?.LootReductionPct is < 0 or > 100) return Results.BadRequest("Redução de loot deve estar entre 0 e 100%.");
    if (inst is { PercentInstanced: 0 or null }) inst = inst with { XpDebuff = null }; // sem instância não há debuff
    // Bônus do dia (XP/loot): o usuário informa; % e minutos são opcionais (pode só lembrar que tinha).
    static bool BadBoost(Boost? x) => x is { Pct: < 1 or > 500 } || x is { Min: < 1 or > 1440 };
    var boosts = req.Boosts is { Xp: null, Loot: null } ? null : req.Boosts;
    if (BadBoost(boosts?.Xp) || BadBoost(boosts?.Loot)) return Results.BadRequest("Bônus inválido.");

    if (CleanGear(req.Gear, out var gear) is { } gearErr) return Results.BadRequest(gearErr);
    var charms = (req.Charms ?? []).Where(c => !string.IsNullOrWhiteSpace(c.Charm) && !string.IsNullOrWhiteSpace(c.Creature))
        .Select(c => new CharmUse(c.Charm.Trim(), c.Creature.Trim())).ToList();
    var prey = (req.Prey ?? []).Where(p => !string.IsNullOrWhiteSpace(p.Creature)).Select(p => p with { Creature = p.Creature.Trim() }).ToList();
    if (prey.Count > 3) return Results.BadRequest("O prey tem no máximo 3 slots.");
    if (prey.Any(p => p.Stars is < 1 or > 10)) return Results.BadRequest("Estrelas do prey vão de 1 a 10.");
    if (prey.Any(p => !preyBonuses.Contains(p.Bonus))) return Results.BadRequest("Bônus de prey inválido.");

    var analyzer = HuntParser.Parse(req.AnalyzerText);
    if (analyzer.SessionMinutes <= 0 && analyzer.Values.Count == 0)
        return Results.BadRequest("Não reconheci o texto como Hunt Analyzer (faltam 'Session:' e os valores).");

    // Sem abates digitados, usa a contagem do próprio analyzer para a criatura da task.
    var bounty = b is null ? null : b with { Creature = b.Creature.Trim(), Kills = b.Kills ?? HuntParser.KillsOf(analyzer, b.Creature.Trim()) };
    var grupo = req.Grupo is "solo" or "duo" or "trio" or "party" ? req.Grupo : null;
    if ((req.Companheiros?.Count ?? 0) > 9) return Results.BadRequest("No máximo 9 companheiros.");
    var rtc = string.IsNullOrWhiteSpace(req.Rtc) ? null : req.Rtc.Trim();
    var local = string.IsNullOrWhiteSpace(req.Local) ? null : req.Local.Trim();
    if (local is not null && (local.Length > 60 || local.Contains('\n'))) return Results.BadRequest("Local grande demais (máx. 60 caracteres).");
    if (rtc is not null && (!rtc.StartsWith("RTC-") || rtc.Length > 2000 || rtc.Contains('\n'))) return Results.BadRequest("Isso não parece um código RTC (começa com RTC-).");
    lock (gate)
    {
        var old = editId is { } eid ? Db.Query(HuntSql + "WHERE h.id=@id AND h.owner_id=@me", ReadHunt, ("@id", eid.ToString()), ("@me", me)).FirstOrDefault() : null;
        if (editId != null && old is null) return Results.NotFound("Esta hunt não existe mais. Recarregue a página."); // de outra conta = não existe
        var comps = new List<Companheiro>();
        foreach (var x in grupo is null or "solo" ? [] : req.Companheiros ?? [])
        {
            if (x.CharId is { } xid)
            {
                if (comps.Any(o => o.CharId == xid)) continue;
                var prev = old?.Companheiros?.Find(o => o.CharId == xid);
                var row = Db.Query("SELECT c.data, c.owner_id, u.handle, u.default_public FROM characters c JOIN users u ON u.id=c.owner_id WHERE c.id=@id", r =>
                    (pc: JsonSerializer.Deserialize<PlayerCharacter>(r.GetString(0), json)!, owner: r.GetString(1), handle: r.GetString(2), dp: r.GetBoolean(3)), ("@id", xid.ToString())).FirstOrDefault();
                if (row.pc is null) { if (prev != null) comps.Add(prev); continue; } // apagado depois de marcado: mantém o que tinha
                var mine = row.owner == me;
                if (!mine && prev is null && !(row.pc.Busca ?? row.dp)) return Results.BadRequest($"{row.pc.Name} não aparece na busca de companheiros.");
                comps.Add(new Companheiro(xid, row.pc.Name, row.pc.Vocation, row.pc.Level, prev?.Skill, mine ? "confirmado" : prev?.Status ?? "pendente", prev?.NoPerfil, row.handle));
            }
            else
            {
                var nome = x.Nome?.Trim() ?? "";
                if (nome.Length is 0 or > 30) return Results.BadRequest("Nome do companheiro: de 1 a 30 letras.");
                if (x.Vocacao is { } v && !vocations.Contains(v)) return Results.BadRequest("Vocação do companheiro inválida.");
                if (x.Level is < 1 or > 5000) return Results.BadRequest("Level do companheiro: de 1 a 5.000.");
                if (x.Skill is { Valor: < 0 or > 200 } || x.Skill?.Nome is { Length: > 20 }) return Results.BadRequest("Skill do companheiro inválida.");
                comps.Add(new Companheiro(null, nome, x.Vocacao, x.Level, x.Skill?.Valor is null ? null : x.Skill, x.Status == "recusado" ? "recusado" : "fora"));
            }
        }
        var isPublic = req.Public ?? old?.Public ?? Convert.ToBoolean(Db.Scalar("SELECT default_public FROM users WHERE id=@id", ("@id", me)));
        var now = old?.SavedAt ?? DateTime.Now;
        var snap = ch is null or { Level: null, Vocation: null, Name: null } ? null : ch with { Name = ch.Name?.Trim(), World = ch.World?.Trim(), Skills = null };
        int added = 0, updated = 0;
        PlayerCharacter? pcNew = null;
        if (req.CharacterId is { } cid)
        {
            var pc = MyChars(me).Find(c => c.Id == cid);
            if (pc is null) return Results.NotFound("Personagem não encontrado. Recarregue a página.");
            var level = ch?.Level ?? pc.Level;
            // Editar mantém o snapshot daquele dia (vocação, mundo, skills); só o level vem do formulário.
            snap = old != null && old.CharacterId == cid && old.Character is { } os
                ? os with { Level = level }
                : new Character(level, pc.Vocation, pc.Name, pc.World, pc.Skills);
            var items = pc.Items ?? [];
            (added, updated) = Chars.MergeGear(items, gear, now);
            pcNew = pc with { Level = level > pc.Level || pc.Level is null ? level : pc.Level, Items = items, UpdatedAt = DateTime.Now }; // level só sobe
            // hunt nova = talismã mais recente do personagem (a Calculadora mostra e a próxima hunt parte dele); editar hunt antiga não mexe
            if (editId is null && b is not null) pcNew = pcNew with { Bounty = (pc.Bounty ?? new CharBounty()) with { Talisman = new Talisman(b.DamagePct, b.LifeLeechPct, b.MoreLootPct, b.BestiaryPct), TalismanAt = now } };
        }
        var hunt = new Hunt(editId ?? Guid.NewGuid(), now, bounty, inst, analyzer, req.AnalyzerText, null, gear, charms, prey, req.PresetName?.Trim(),
            snap, req.CharacterId, me, Boosts: boosts, Grupo: grupo, Companheiros: comps.Count > 0 ? comps : null, Rtc: rtc, Local: local);
        using var c = Db.Open(); using var tx = c.BeginTransaction();
        Db.Exec(c, tx, "REPLACE INTO hunts (id, owner_id, is_public, hidden, saved_at, data) VALUES (@id, @o, @p, 0, @t, @d)",
            ("@id", hunt.Id.ToString()), ("@o", me), ("@p", isPublic), ("@t", now), ("@d", JsonSerializer.Serialize(hunt, json)));
        if (pcNew != null) Db.Exec(c, tx, "UPDATE characters SET data=@d WHERE id=@id AND owner_id=@o", ("@d", JsonSerializer.Serialize(pcNew, json)), ("@id", pcNew.Id.ToString()), ("@o", me));
        tx.Commit();
        return Results.Ok(new { hunt = hunt with { Public = isPublic, Owner = (string?)Db.Scalar("SELECT handle FROM users WHERE id=@id", ("@id", me)) }, inventoryAdded = added, inventoryUpdated = updated });
    }
}

app.MapPut("/api/hunts/{id:guid}/visibility", (HttpContext ctx, Guid id, VisReq v) =>
    Db.Exec("UPDATE hunts SET is_public=@p WHERE id=@id AND owner_id=@me", ("@p", v.Public), ("@id", id.ToString()), ("@me", Me(ctx))) == 1 ? Results.NoContent() : Results.NotFound())
    .RequireAuthorization();

app.MapDelete("/api/hunts/{id:guid}", (HttpContext ctx, Guid id) =>
    Db.Exec("DELETE FROM hunts WHERE id=@id AND owner_id=@me", ("@id", id.ToString()), ("@me", Me(ctx))) == 1 ? Results.NoContent() : Results.NotFound())
    .RequireAuthorization();

// Restaura uma hunt apagada (botão "Desfazer"). Não pode tomar o id de outra conta.
app.MapPut("/api/hunts/{id:guid}", (HttpContext ctx, Guid id, Hunt hunt) =>
{
    if (hunt.Id != id) return Results.BadRequest("Id diferente.");
    var me = Me(ctx);
    lock (gate)
    {
        if (Db.Scalar("SELECT owner_id FROM hunts WHERE id=@id", ("@id", id.ToString())) is string o && o != me) return Results.NotFound();
        var h = hunt with { OwnerId = me, Owner = null, Public = null };
        Db.Exec("REPLACE INTO hunts (id, owner_id, is_public, hidden, saved_at, data) VALUES (@id, @o, @p, 0, @t, @d)",
            ("@id", id.ToString()), ("@o", me), ("@p", hunt.Public ?? false), ("@t", h.SavedAt), ("@d", JsonSerializer.Serialize(h, json)));
    }
    return Results.Ok(hunt);
}).RequireAuthorization();

/* ---------- personagens e presets: só do dono ---------- */
app.MapGet("/api/characters", (HttpContext ctx) => MyChars(Me(ctx)).OrderBy(c => c.Name)).RequireAuthorization();

// POST cria; PUT atualiza ou restaura (Desfazer da exclusão) com o mesmo id.
IResult PutChar(string me, PlayerCharacter body, Guid id, bool create)
{
    if (CleanChar(body, me, out var c) is { } err) return Results.BadRequest(err);
    lock (gate)
    {
        if (Db.Scalar("SELECT owner_id FROM characters WHERE id=@id", ("@id", id.ToString())) is string o && o != me) return Results.NotFound();
        var all = MyChars(me);
        if (all.Any(x => x.Id != id && string.Equals(x.Name, c.Name, StringComparison.OrdinalIgnoreCase) && string.Equals(x.World ?? "", c.World ?? "", StringComparison.OrdinalIgnoreCase)))
            return Results.Conflict(c.World is null ? $"Já existe um {c.Name}." : $"Já existe um {c.Name} em {c.World}.");
        var old = all.Find(x => x.Id == id);
        if (create && old != null) return Results.Conflict("Id já usado.");
        var now = DateTime.Now;
        // o editor do Perfil não mexe no Task Board (só o endpoint /bounty e a hunt nova); o Desfazer da exclusão traz o dele de volta
        if (old != null) c = c with { Bounty = old.Bounty };
        else if (CleanBounty(c.Bounty, out var nb) is { } be) return Results.BadRequest(be); else c = c with { Bounty = nb };
        // CharmsAt só muda quando os charms mudam (a recomendação avisa se estão velhos); o Desfazer da exclusão (old null) traz a data que tinha
        var sameCharms = (old?.Charms ?? []).OrderBy(k => k.Key).SequenceEqual((c.Charms ?? []).OrderBy(k => k.Key));
        c = c with { CharmsAt = c.Charms is not { Count: > 0 } ? null : old is null ? c.CharmsAt ?? DateTime.Now : sameCharms ? old.CharmsAt : DateTime.Now };
        c = c with { Id = id, CreatedAt = old?.CreatedAt ?? (c.CreatedAt == default ? now : c.CreatedAt), UpdatedAt = now };
        Db.Exec("REPLACE INTO characters (id, owner_id, data) VALUES (@id, @o, @d)", ("@id", id.ToString()), ("@o", me), ("@d", JsonSerializer.Serialize(c, json)));
        return Results.Ok(c);
    }
}
app.MapPost("/api/characters", (HttpContext ctx, PlayerCharacter c) => PutChar(Me(ctx), c, Guid.NewGuid(), true)).RequireAuthorization();
app.MapPut("/api/characters/{id:guid}", (HttpContext ctx, Guid id, PlayerCharacter c) => PutChar(Me(ctx), c, id, false)).RequireAuthorization();
// Calculadora: troca só o Task Board do personagem (nunca reenvia o personagem inteiro, nem um inventário velho).
app.MapPut("/api/characters/{id:guid}/bounty", (HttpContext ctx, Guid id, CharBounty body) =>
{
    if (CleanBounty(body, out var b) is { } err) return Results.BadRequest(err);
    lock (gate)
    {
        var me = Me(ctx); var pc = MyChars(me).Find(x => x.Id == id); if (pc is null) return Results.NotFound("Personagem não encontrado. Recarregue a página.");
        var old = pc.Bounty; // o talismã só ganha data nova quando muda
        if (b!.Talisman is { } t && old?.Talisman != t) b = b with { TalismanAt = DateTime.Now };
        else b = b with { Talisman = b.Talisman ?? old?.Talisman, TalismanAt = old?.TalismanAt }; // sem talismã no corpo = mantém o gravado
        pc = pc with { Bounty = b };
        Db.Exec("UPDATE characters SET data=@d WHERE id=@id AND owner_id=@o", ("@d", JsonSerializer.Serialize(pc, json)), ("@id", id.ToString()), ("@o", me));
        return Results.Ok(pc);
    }
}).RequireAuthorization();
// Excluir não mexe nas hunts: elas guardam o snapshot e o id (o Desfazer volta com o mesmo id).
app.MapDelete("/api/characters/{id:guid}", (HttpContext ctx, Guid id) =>
    Db.Exec("DELETE FROM characters WHERE id=@id AND owner_id=@me", ("@id", id.ToString()), ("@me", Me(ctx))) == 1 ? Results.NoContent() : Results.NotFound())
    .RequireAuthorization();

app.MapGet("/api/presets", (HttpContext ctx) => ctx.User.Identity?.IsAuthenticated == true
    ? Db.Query("SELECT data FROM presets WHERE owner_id=@me ORDER BY name", r => JsonSerializer.Deserialize<Preset>(r.GetString(0), json)!, ("@me", Me(ctx))) : []);

app.MapPut("/api/presets", (HttpContext ctx, Preset p) =>
{
    if (string.IsNullOrWhiteSpace(p.Name)) return Results.BadRequest("Dê um nome ao preset.");
    if (p.Name.Trim().Length > 100) return Results.BadRequest("Nome do preset longo demais.");
    if (CleanGear(p.Gear, out var gear) is { } err) return Results.BadRequest(err);
    if (gear.Count == 0) return Results.BadRequest("O preset está sem itens.");
    var preset = new Preset(p.Name.Trim(), gear); // mesmo nome = atualizar (a coluna não diferencia maiúsculas)
    Db.Exec("REPLACE INTO presets (owner_id, name, data) VALUES (@o, @n, @d)", ("@o", Me(ctx)), ("@n", preset.Name), ("@d", JsonSerializer.Serialize(preset, json)));
    return Results.Ok(preset);
}).RequireAuthorization();

app.MapDelete("/api/presets/{name}", (HttpContext ctx, string name) =>
    Db.Exec("DELETE FROM presets WHERE owner_id=@o AND name=@n", ("@o", Me(ctx)), ("@n", name)) == 1 ? Results.NoContent() : Results.NotFound())
    .RequireAuthorization();

app.Run();

public record LoginReq(string? Handle, string? Password, bool Remember = true);
public record SignupReq(string? Handle, string? Password, string? Website = null);
public record PrefsReq(bool? DefaultPublic, bool? SeenHint);
public record PasswordReq(string? Current, string? Next);
public record CodeReq(string? Code);
public record VisReq(bool Public);

// Campos de recompensa são opcionais e ficam como o usuário digitou: o Rubinot não publica a fórmula de XP nem os pontos.
public record Bounty(string Creature, bool Elite, int? Kills, double DamagePct, double LifeLeechPct, double MoreLootPct, double BestiaryPct,
    string? Difficulty = null, string? Rarity = null, int? KillsRequired = null, long? XpReward = null,
    int? BountyPoints = null, int? EliteBountyPoints = null, int? ForgeDust = null,
    bool? XpInAnalyzer = null); // a XP da recompensa já estava no analyzer colado? Só registro: o app não desconta nada.
// Snapshot do personagem no dia da hunt (as skills vêm do personagem salvo).
public record Character(int? Level, string? Vocation, string? Name = null, string? World = null, Dictionary<string, int>? Skills = null);
// Personagem salvo. OwnerId = id da conta; "local" = dado de antes do login, sem dono até usar o código de importação.
// Skills ficam como o usuário digitou: o app não calcula nada com elas (Rubinot é diferente do Tibia).
public record PlayerCharacter(Guid Id, string? OwnerId, string Name, string? World, int? Level, string? Vocation,
    Dictionary<string, int>? Skills, List<OwnedItem>? Items, DateTime CreatedAt = default, DateTime UpdatedAt = default, Outfit? Outfit = null,
    CharBounty? Bounty = null, Dictionary<string, int>? Charms = null, DateTime? CharmsAt = null, bool? Busca = null); // Busca: aparece na busca de companheiros (null = segue a visibilidade da conta)
// Task Board do personagem (Calculadora): dificuldade, Preferred List, indesejadas e talismã. TalismanAt = de quando é o talismã
// (salvar uma hunt nova também grava aqui), para valer sempre o mais novo entre este e o da última hunt.
public record CharBounty(string? Difficulty = null, List<string>? Preferred = null, List<string>? Unwanted = null, Talisman? Talisman = null, DateTime? TalismanAt = null);
public record Talisman(double DamagePct, double LifeLeechPct, double MoreLootPct, double BestiaryPct);
// Avatar: looktype do Tibia (o sexo vem nele), addons 0–3 (bits) e cores 0–132 da paleta do cliente.
public record Outfit(int Type, int Addons = 0, int Head = 0, int Body = 0, int Legs = 0, int Feet = 0);
// Place: equipped | bank. Hunt = já usado em hunt. Base para a futura recomendação de set (não implementada).
public record OwnedItem(string Name, int Count, int? Tier, string Place, bool Hunt, DateTime? LastHunt = null);
// XpDebuff: estava com o −30% de XP base da 2ª metade das horas da instância (wiki do Rubinot, Instâncias).
public record InstanceInfo(string? Hunt, double? PercentInstanced, double? LootReductionPct, bool? XpDebuff = null);
// Slot: head, neck, armor, weapon, offhand, legs, feet, ring, extra (null em hunts antigas).
public record GearItem(string Name, int? Tier, List<string>? Imbuements, string? Slot = null,
    int? ProficiencyLevel = null, List<WeaponPerk>? Perks = null);
// Perk ativo num nível da Weapon Proficiency. Text null = nível sem perk escolhido. Shaped = trocado no Perk Shaping (rank 0–10).
public record WeaponPerk(int Level, string? Text, bool Shaped = false, int? Rank = null);
public record CharmUse(string Charm, string Creature);
public record PreyUse(string Creature, string Bonus, int Stars);
public record Preset(string Name, List<GearItem> Gear);
public record SaveRequest(string AnalyzerText, Bounty? Bounty, InstanceInfo? Instance,
    List<GearItem>? Gear, List<CharmUse>? Charms, List<PreyUse>? Prey, string? PresetName, Character? Character = null, Guid? CharacterId = null, bool? Public = null, Boosts? Boosts = null, string? Grupo = null, List<Companheiro>? Companheiros = null, string? Rtc = null, string? Local = null);
// Equipment (texto livre) é o formato antigo, mantido só para ler hunts salvas antes do Gear.
public record Hunt(Guid Id, DateTime SavedAt, Bounty? Bounty, InstanceInfo? Instance, AnalyzerData Analyzer, string AnalyzerText,
    string? Equipment = null, List<GearItem>? Gear = null, List<CharmUse>? Charms = null, List<PreyUse>? Prey = null, string? PresetName = null, Character? Character = null,
    Guid? CharacterId = null, string? OwnerId = null,
    bool? Public = null, string? Owner = null, Boosts? Boosts = null, string? Grupo = null, List<Companheiro>? Companheiros = null, string? Rtc = null, string? Local = null); // Local: onde foi a hunt (nome do guia ou texto livre); hunts antigas usam instance.hunt. Rtc: código de rotação de magias usado (texto 'RTC-…'). Grupo: solo|duo|trio|party (null = não informado); Public e Owner (@handle) vêm das colunas do banco na leitura
// Quem caçou junto (docs/hunt-grupo-ux.md). CharId = personagem do site; null = de fora. Status: pendente | confirmado | recusado | fora.
// NoPerfil = o dono do personagem marcado pôs a hunt no perfil dele. Skill do personagem do site só vem do dono dele, ao confirmar.
public record Companheiro(Guid? CharId, string Nome, string? Vocacao = null, int? Level = null, SkillVal? Skill = null, string? Status = null, bool? NoPerfil = null, string? Dono = null);
public record SkillVal(string Nome, int? Valor);
public record MarcacaoReq(Guid CharId, bool Participou, bool Perfil, int? Skill = null);
public record Boost(int? Pct, int? Min);
public record Boosts(Boost? Xp, Boost? Loot);

public static class Chars
{
    public const string LocalOwner = "local";

    public static string[] SkillsOf(string? voc) => voc switch
    {
        "Knight" => ["sword", "axe", "club", "shielding", "magic"],
        "Paladin" => ["distance", "shielding", "magic"],
        "Sorcerer" or "Druid" => ["magic", "shielding"],
        "Monk" => ["fist", "magic", "shielding"],
        _ => [],
    };

    // Itens da hunt entram no inventário: novo = 1 equipado de hunt; existente = só tier e marca. Nada duplica, nada sai.
    public static (int added, int updated) MergeGear(List<OwnedItem> items, List<GearItem> gear, DateTime when)
    {
        int added = 0, updated = 0;
        foreach (var g in gear)
        {
            var i = items.FindIndex(x => string.Equals(x.Name, g.Name, StringComparison.OrdinalIgnoreCase));
            if (i < 0) { items.Insert(0, new OwnedItem(g.Name, 1, g.Tier, "equipped", true, when)); added++; continue; }
            var it = items[i];
            // Hunt mais antiga que a última registrada (edição) não volta o tier nem a data.
            if (it.LastHunt is { } lh && when < lh) { items[i] = it with { Hunt = true }; continue; }
            if (g.Tier is { } t && it.Tier != t) updated++;
            items[i] = it with { Tier = g.Tier ?? it.Tier, Hunt = true, LastHunt = when };
        }
        return (added, updated);
    }

    // Hunts com nome viram personagens (nome + mundo, sem diferenciar maiúsculas), com os dados da hunt mais recente.
    public static (List<PlayerCharacter>, List<Hunt>) Migrate(List<Hunt> hunts, DateTime now)
    {
        var chars = new List<PlayerCharacter>();
        var outHunts = new List<Hunt>();
        foreach (var h in hunts.OrderByDescending(h => h.SavedAt))
        {
            var c = h.Character;
            if (h.CharacterId != null || string.IsNullOrWhiteSpace(c?.Name)) { outHunts.Add(h); continue; }
            var pc = chars.Find(x => string.Equals(x.Name, c.Name.Trim(), StringComparison.OrdinalIgnoreCase) && string.Equals(x.World ?? "", c.World?.Trim() ?? "", StringComparison.OrdinalIgnoreCase));
            if (pc is null)
            {
                pc = new PlayerCharacter(Guid.NewGuid(), LocalOwner, c.Name.Trim(), string.IsNullOrWhiteSpace(c.World) ? null : c.World.Trim(), c.Level, c.Vocation, [], [], now, now);
                chars.Add(pc);
            }
            if (h.Gear is { Count: > 0 }) MergeGear(pc.Items!, h.Gear, h.SavedAt);
            outHunts.Add(h with { CharacterId = pc.Id, OwnerId = LocalOwner });
        }
        return (chars, outHunts);
    }

    public static void SelfTest()
    {
        var t0 = new DateTime(2026, 12, 1);
        Hunt H(string? name, string? world, int lvl, int day, params GearItem[] g) =>
            new(Guid.NewGuid(), t0.AddDays(day), new Bounty("Lion Hydra", false, 1, 0, 0, 0, 0), null, HuntParser.Parse("Session: 00:30h"), "",
                Gear: [.. g], Character: name is null ? null : new Character(lvl, "Sorcerer", name, world));
        var (cs, hs) = Migrate([H("Thesas", "Dimensian", 500, 1, new GearItem("Hailstorm Rod", 1, null)), H("thesas", "dimensian", 512, 2, new GearItem("Hailstorm Rod", 2, null)), H(null, null, 0, 3)], t0);
        if (cs.Count != 1 || cs[0].Level != 512 || hs.Count(h => h.CharacterId == cs[0].Id) != 2 || hs.Count(h => h.CharacterId is null) != 1)
            throw new Exception("migração de personagens");
        if (cs[0].Items is not [{ Name: "Hailstorm Rod", Count: 1, Hunt: true }]) throw new Exception("migração: itens duplicados");
        var inv = new List<OwnedItem> { new("Hailstorm Rod", 3, 1, "bank", false) };
        var (a, u) = MergeGear(inv, [new GearItem("hailstorm rod", 2, null), new GearItem("Magic Plate Armor", null, null)], t0);
        if (a != 1 || u != 1 || inv.Count != 2 || inv[1] is not { Count: 3, Tier: 2, Place: "bank", Hunt: true }) throw new Exception("inventário automático");
        var (_, u2) = MergeGear(inv, [new GearItem("Hailstorm Rod", 0, null)], t0.AddDays(-5));
        if (u2 != 0 || inv[1].Tier != 2 || inv[1].LastHunt != t0) throw new Exception("hunt antiga rebaixou o inventário");
        if (SkillsOf("Monk") is not ["fist", "magic", "shielding"]) throw new Exception("skills do Monk");
    }
}
