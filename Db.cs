using System.Security.Cryptography;
using System.Text.Json;
using MySqlConnector;

namespace BountyTaskRubinot;

// MySQL: cada hunt, personagem e preset é o mesmo JSON de antes, numa coluna data, mais as colunas para filtrar.
public static class Db
{
    public static string Conn = "";

    // GuidFormat=None: os ids CHAR(36) voltam como texto, igual ao que foi gravado.
    public static MySqlConnection Open() { var c = new MySqlConnection(new MySqlConnectionStringBuilder(Conn) { GuidFormat = MySqlGuidFormat.None }.ConnectionString); c.Open(); return c; }

    static MySqlCommand Cmd(MySqlConnection c, MySqlTransaction? tx, string sql, (string, object?)[] p)
    {
        var cmd = new MySqlCommand(sql, c, tx);
        foreach (var (k, v) in p) cmd.Parameters.AddWithValue(k, v ?? DBNull.Value);
        return cmd;
    }
    public static int Exec(string sql, params (string, object?)[] p) { using var c = Open(); using var cmd = Cmd(c, null, sql, p); return cmd.ExecuteNonQuery(); }
    public static int Exec(MySqlConnection c, MySqlTransaction tx, string sql, params (string, object?)[] p) { using var cmd = Cmd(c, tx, sql, p); return cmd.ExecuteNonQuery(); }
    public static object? Scalar(string sql, params (string, object?)[] p) { using var c = Open(); using var cmd = Cmd(c, null, sql, p); var v = cmd.ExecuteScalar(); return v is DBNull ? null : v; }
    public static List<T> Query<T>(string sql, Func<MySqlDataReader, T> map, params (string, object?)[] p)
    {
        using var c = Open(); using var cmd = Cmd(c, null, sql, p); using var r = cmd.ExecuteReader();
        var list = new List<T>(); while (r.Read()) list.Add(map(r)); return list;
    }

    public static void Init() => Exec("""
        CREATE TABLE IF NOT EXISTS users (id CHAR(36) PRIMARY KEY, handle VARCHAR(20) NOT NULL UNIQUE, pass_hash VARCHAR(200) NOT NULL, created_at DATETIME NOT NULL,
          default_public TINYINT(1) NOT NULL DEFAULT 1, seen_hint TINYINT(1) NOT NULL DEFAULT 0, temp_pass TINYINT(1) NOT NULL DEFAULT 0, epoch INT NOT NULL DEFAULT 0);
        CREATE TABLE IF NOT EXISTS hunts (id CHAR(36) PRIMARY KEY, owner_id VARCHAR(36) NOT NULL, is_public TINYINT(1) NOT NULL, hidden TINYINT(1) NOT NULL DEFAULT 0,
          saved_at DATETIME NOT NULL, data LONGTEXT NOT NULL, INDEX ix_owner (owner_id), INDEX ix_pub (is_public, saved_at));
        CREATE TABLE IF NOT EXISTS characters (id CHAR(36) PRIMARY KEY, owner_id VARCHAR(36) NOT NULL, data LONGTEXT NOT NULL, INDEX ix_owner (owner_id));
        CREATE TABLE IF NOT EXISTS presets (owner_id VARCHAR(36) NOT NULL, name VARCHAR(100) NOT NULL, data LONGTEXT NOT NULL, PRIMARY KEY (owner_id, name));
        """);

    // Uma vez: os JSON de antes do login entram com dono "local", particulares, e viram *.antes-mysql.json (cópia).
    public static void ImportJson(string dir, JsonSerializerOptions json)
    {
        string F(string n) => Path.Combine(dir, n + ".json");
        if (!File.Exists(F("hunts")) && !File.Exists(F("characters")) && !File.Exists(F("presets"))) return;
        List<T> L<T>(string n) => File.Exists(F(n)) ? JsonSerializer.Deserialize<List<T>>(File.ReadAllText(F(n)), json) ?? [] : [];
        var hunts = L<Hunt>("hunts"); var chars = L<PlayerCharacter>("characters");
        if (!File.Exists(F("characters"))) (chars, hunts) = Chars.Migrate(hunts, DateTime.Now); // hunts de antes dos personagens
        using var c = Open(); using var tx = c.BeginTransaction();
        foreach (var h in hunts)
            Exec(c, tx, "INSERT IGNORE INTO hunts (id, owner_id, is_public, saved_at, data) VALUES (@id, 'local', 0, @t, @d)",
                ("@id", h.Id.ToString()), ("@t", h.SavedAt), ("@d", JsonSerializer.Serialize(h with { OwnerId = Chars.LocalOwner }, json)));
        foreach (var ch in chars)
            Exec(c, tx, "INSERT IGNORE INTO characters (id, owner_id, data) VALUES (@id, 'local', @d)", ("@id", ch.Id.ToString()), ("@d", JsonSerializer.Serialize(ch with { OwnerId = Chars.LocalOwner }, json)));
        foreach (var p in L<Preset>("presets"))
            Exec(c, tx, "INSERT IGNORE INTO presets (owner_id, name, data) VALUES ('local', @n, @d)", ("@n", p.Name), ("@d", JsonSerializer.Serialize(p, json)));
        tx.Commit();
        foreach (var n in new[] { "hunts", "characters", "presets" }) if (File.Exists(F(n))) File.Move(F(n), Path.Combine(dir, n + ".antes-mysql.json"), overwrite: true);
        Console.WriteLine($"Importados do JSON: {hunts.Count} hunts e {chars.Count} personagens (sem dono até usar o código de importação).");
    }
}

public static class Auth
{
    const int Iter = 600_000;
    static readonly string Dummy = Hash("senha-que-ninguem-usa");
    static readonly string[] Reserved = ["admin", "perfil", "entrar", "rubinot", "suporte", "geral", "minhas", "local"];

    // PBKDF2-SHA256 com sal: "pbkdf2$iterações$sal$hash".
    public static string Hash(string pw)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        return $"pbkdf2${Iter}${Convert.ToBase64String(salt)}${Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(pw, salt, Iter, HashAlgorithmName.SHA256, 32))}";
    }
    public static bool Verify(string pw, string? stored)
    {
        var p = (stored ?? Dummy).Split('$');
        if (p.Length != 4 || !int.TryParse(p[1], out var it)) return false;
        var ok = CryptographicOperations.FixedTimeEquals(Rfc2898DeriveBytes.Pbkdf2(pw, Convert.FromBase64String(p[2]), it, HashAlgorithmName.SHA256, 32), Convert.FromBase64String(p[3]));
        return ok && stored != null;
    }

    public static string? HandleError(string h) =>
        h.Length < 3 ? "Mínimo de 3 caracteres." : h.Length > 20 ? "Máximo de 20 caracteres." :
        !System.Text.RegularExpressions.Regex.IsMatch(h, "^[a-z][a-z0-9_.]*$") ? (char.IsAsciiLetterLower(h[0]) ? "Use só letras minúsculas, números, _ e ponto." : "Comece com uma letra.") :
        Reserved.Contains(h) ? "Esse @handle é reservado." : null;
    public static string? PasswordError(string pw, string handle) =>
        pw.Length < 10 ? "A senha precisa de pelo menos 10 caracteres." : pw.Length > 200 ? "Senha longa demais." :
        string.Equals(pw, handle, StringComparison.OrdinalIgnoreCase) ? "A senha não pode ser o seu @handle." : null;

    // Código sem letras que confundem (0/O, 1/l/I).
    public static string NewCode(int n = 8)
    {
        const string abc = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
        var s = new string(Enumerable.Range(0, n).Select(_ => abc[RandomNumberGenerator.GetInt32(abc.Length)]).ToArray());
        return s[..(n / 2)] + "-" + s[(n / 2)..];
    }

    // Admin: senha temporária (a pessoa troca em Perfil › Conta). Desconecta os outros dispositivos.
    public static string ResetPassword(string handle)
    {
        var pw = NewCode(12).Replace("-", "").ToLowerInvariant();
        return Db.Exec("UPDATE users SET pass_hash=@p, temp_pass=1, epoch=epoch+1 WHERE handle=@h", ("@p", Hash(pw)), ("@h", handle)) == 1
            ? $"Senha temporária de @{handle}: {pw}" : $"@{handle} não existe.";
    }

    public static void SelfTest()
    {
        var h = Hash("uma senha boa");
        if (!Verify("uma senha boa", h) || Verify("uma senha bo", h) || Verify("x", null)) throw new Exception("hash de senha");
        if (Hash("a") == Hash("a")) throw new Exception("sal da senha");
        if (HandleError("lucas") != null || HandleError("Lu") == null || HandleError("1abc") == null || HandleError("admin") == null || HandleError("a b c") == null) throw new Exception("regras do @handle");
        if (PasswordError("123456789", "x") == null || PasswordError("lucas12345", "lucas12345") == null || PasswordError("cavalo bateria", "lucas") != null) throw new Exception("regras da senha");
        var lim = new Limiter(2, TimeSpan.FromMinutes(1));
        lim.Hit("k"); if (lim.Blocked("k") != null) throw new Exception("limite cedo demais");
        lim.Hit("k"); if (lim.Blocked("k") is null) throw new Exception("limite não bloqueou");
        lim.Clear("k"); if (lim.Blocked("k") != null) throw new Exception("limite não limpou");
    }
}

// Limite de tentativas em memória. shortcut: zera ao reiniciar o servidor e vale para um servidor só; usar o banco se houver mais de um.
public class Limiter(int max, TimeSpan window)
{
    readonly Dictionary<string, List<DateTime>> hits = [];
    public DateTime? Blocked(string key) { lock (hits) { Prune(key); return hits.TryGetValue(key, out var l) && l.Count >= max ? l[0] + window : null; } }
    public void Hit(string key)
    {
        lock (hits)
        {
            if (hits.Count > 10_000) foreach (var k in hits.Keys.ToList()) Prune(k); // não deixa crescer com @handles inventados
            Prune(key); (hits.TryGetValue(key, out var l) ? l : hits[key] = []).Add(DateTime.UtcNow);
        }
    }
    public void Clear(string key) { lock (hits) hits.Remove(key); }
    void Prune(string key) { if (hits.TryGetValue(key, out var l) && l.RemoveAll(t => t < DateTime.UtcNow - window) >= 0 && l.Count == 0) hits.Remove(key); }
}
