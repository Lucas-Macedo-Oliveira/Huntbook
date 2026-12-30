using System.Diagnostics;
using System.Text.RegularExpressions;

namespace BountyTaskRubinot;

public class AnalyzerData
{
    public string? SessionStart { get; set; }
    public string? SessionEnd { get; set; }
    public double SessionMinutes { get; set; }
    // Rótulos exatamente como o cliente copia (ex.: "Raw XP Gain", "Loot", "Balance"): assim campos extras do cliente Rubinot não se perdem.
    public Dictionary<string, long> Values { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, int> KilledMonsters { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, int> LootedItems { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public static partial class HuntParser
{
    [GeneratedRegex(@"From\s+(.+?)\s+to\s+(.+)$", RegexOptions.IgnoreCase)] private static partial Regex SessionDataRx();
    [GeneratedRegex(@"^session(\s+length)?:", RegexOptions.IgnoreCase)] private static partial Regex SessionRx();
    [GeneratedRegex(@"^(\d+):(\d+)")] private static partial Regex DurationRx();
    [GeneratedRegex(@"^(\d+)x\s+(.+)$")] private static partial Regex CountRx();
    [GeneratedRegex(@"^([^:]+):\s*(-?[\d.,]+)\s*$")] private static partial Regex ValueRx();

    public static AnalyzerData Parse(string text)
    {
        var d = new AnalyzerData();
        Dictionary<string, int>? section = null;
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0) continue;

            if (line.StartsWith("Session data:", StringComparison.OrdinalIgnoreCase))
            {
                var m = SessionDataRx().Match(line);
                if (m.Success) { d.SessionStart = m.Groups[1].Value; d.SessionEnd = m.Groups[2].Value; }
                continue;
            }
            // Cliente oficial: "Session: 01:30h"; cliente Rubinot: "Session length: 00:30h".
            var s = SessionRx().Match(line);
            if (s.Success)
            {
                var m = DurationRx().Match(line[s.Length..].Trim());
                if (m.Success) d.SessionMinutes = int.Parse(m.Groups[1].Value) * 60 + int.Parse(m.Groups[2].Value);
                section = null;
                continue;
            }
            if (line.StartsWith("Killed Monsters", StringComparison.OrdinalIgnoreCase)) { section = d.KilledMonsters; continue; }
            if (line.StartsWith("Looted Items", StringComparison.OrdinalIgnoreCase)) { section = d.LootedItems; continue; }

            var c = CountRx().Match(line);
            if (section != null && c.Success)
            {
                var name = c.Groups[2].Value.Trim();
                section[name] = section.GetValueOrDefault(name) + int.Parse(c.Groups[1].Value);
                continue;
            }
            var v = ValueRx().Match(line);
            if (v.Success)
            {
                // O analyzer só mostra inteiros; "," e "." são separadores de milhar.
                d.Values[v.Groups[1].Value.Trim()] = long.Parse(v.Groups[2].Value.Replace(",", "").Replace(".", ""));
                section = null;
            }
        }
        d.SessionMinutes = ExactMinutes(d.SessionStart, d.SessionEnd, d.SessionMinutes);
        return d;
    }

    // "Session length" vem arredondado para baixo (18:16 vira 18); o "Session data" tem os segundos.
    // Só usa início/fim quando batem com a duração arredondada (até 1 min a mais), senão fica a do analyzer.
    public static double ExactMinutes(string? start, string? end, double rounded)
    {
        const string f = "yyyy-MM-dd, HH:mm:ss";
        var ci = System.Globalization.CultureInfo.InvariantCulture;
        if (!DateTime.TryParseExact(start, f, ci, default, out var a) || !DateTime.TryParseExact(end, f, ci, default, out var b)) return rounded;
        var m = (b - a).TotalMinutes;
        return m > 0 && (rounded <= 0 || (m >= rounded && m < rounded + 1)) ? Math.Round(m, 4) : rounded;
    }

    // shortcut: o analyzer pode listar o nome no plural ("dragon lords"); basta "s"/"es". Se aparecer outro plural irregular, mapear aqui.
    public static int? KillsOf(AnalyzerData d, string creature)
    {
        foreach (var name in new[] { creature, creature + "s", creature + "es" })
            if (d.KilledMonsters.TryGetValue(name, out var n)) return n;
        return null;
    }

    public static void SelfTest()
    {
        const string sample = """
            Session data: From 2026-12-27, 20:00:00 to 2026-12-27, 21:30:00
            Session: 01:30h
            Raw XP Gain: 3,456,789
            XP Gain: 5,185,183
            Raw XP/h: 2,304,526
            XP/h: 3,456,788
            Loot: 1.234.567
            Supplies: 456,789
            Balance: -12,345
            Damage: 12,345,678
            Healing: 2,345,678
            Killed Monsters:
              612x dragon lords
              20x dragons
            Looted Items:
              3x a dragon shield
              1x a royal helmet
            """;
        var d = Parse(sample);
        Debug.Assert(d.SessionMinutes == 90);
        Debug.Assert(d.SessionStart == "2026-12-27, 20:00:00");
        Debug.Assert(d.Values["Raw XP Gain"] == 3456789);
        Debug.Assert(d.Values["Loot"] == 1234567);
        Debug.Assert(d.Values["Balance"] == -12345);
        Debug.Assert(d.KilledMonsters.Count == 2 && d.LootedItems["a dragon shield"] == 3);
        Debug.Assert(KillsOf(d, "Dragon Lord") == 612);
        Debug.Assert(KillsOf(d, "Dragon") == 20);
        Debug.Assert(KillsOf(d, "Demon") == null);
        if (d.SessionMinutes != 90 || KillsOf(d, "Dragon Lord") != 612 || d.Values["Balance"] != -12345)
            throw new Exception("selftest falhou"); // Debug.Assert some em Release
        var r = Parse("Session length: 00:30h\nRaw XP Gain: 2.149.266\nKilled Monsters: \n    321x Lion Hydra");
        if (r.SessionMinutes != 30 || r.Values["Raw XP Gain"] != 2149266 || KillsOf(r, "Lion Hydra") != 321)
            throw new Exception("selftest Rubinot falhou");
        var x = Parse("Session data: From 2026-12-28, 21:37:11 to 2026-12-28, 21:55:27\nSession length: 00:18h\nRaw XP Gain: 612.167");
        if (Math.Abs(x.SessionMinutes - 18.2667) > 0.001) throw new Exception("selftest duração exata falhou");
        if (ExactMinutes("2026-12-28, 10:00:00", "2026-12-28, 12:00:00", 30) != 30) throw new Exception("selftest duração: início/fim que não batem");
    }
}
