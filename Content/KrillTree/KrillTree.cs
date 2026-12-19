using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ModLoader;

namespace FishMode.Content.KrillTree;

public class KrillTree
{
    private static readonly Dictionary<int, Krill> _krills = [];
    public static IReadOnlyDictionary<int, Krill> Krills => _krills;

    private readonly HashSet<int> _unlocked = [];
    public IReadOnlyCollection<int> Unlocked => _unlocked;
    public readonly int[] activated = [-1, -1, -1, -1, -1, -1];
    public bool IsActivated(int id) => activated[Krills[id].Level - 1] == id;
    public void Toggle(int id) => activated[Krills[id].Level - 1] = activated[Krills[id].Level - 1] == id ? -1 : id;
    internal static void Register(Krill krill)
    {
        krill._id = _krills.Count;
        _krills.Add(krill._id, krill);
    }
    public static void EvaluateUnlocks()
    {
        foreach (var krill in Krills)
        {
            krill.Value.Unlocks.Clear();
            krill.Value.Combinations.Clear();
            foreach (var unlock in krill.Value.UnlockTypes)
                krill.Value.Unlocks.Add(Krills.FirstOrDefault(k => k.Value.GetType() == unlock).Key);
            foreach(var combination in krill.Value.CombinesWith)
            {
                var combineID = Krills.FirstOrDefault(k => k.Value.GetType() == combination).Key;
                krill.Value.Combinations.Add(combineID);
                Krills[combineID].Combinations.Add(krill.Key);
            }
        }
    }
    public void ClearUnlocks() => _unlocked.Clear();
    public static bool AtGameStageForKrill(int level) => level switch
    {
        1 => true,
        2 => NPC.DownedAnyPreHardmodeBoss,
        3 => NPC.downedBoss3,
        4 => NPC.downedMechBossAny,
        5 => NPC.downedGolemBoss,
        6 => NPC.downedMoonlord
    };
    public bool CanUnlock(int id)
    {
        if (!_krills.TryGetValue(id, out Krill? krill) || _unlocked.Contains(id)) return false;
        bool gameStage = AtGameStageForKrill(krill.Level);
        if (!gameStage) return false;
        if (_unlocked.Any(u => Krills[u].Unlocks.Contains(id))) return true;
        return !Krills.Any(k => k.Value.Unlocks.Contains(id));
    }
    public void Unlock(int id) => _unlocked.Add(id);
    public static IEnumerable<(int from, int to)> Connections()
    {
        foreach (var k in _krills)
            foreach (var to in k.Value.Unlocks)
                yield return (k.Key, to);
    }
    public string[] SerializeUnlocks()
    {
        var unlockedNames = new List<string>();
        foreach (var id in _unlocked)
        {
            unlockedNames.Add(Krills[id].FullName);
        }
        return [.. unlockedNames];
    }
    public string[] SerializeActivated()
    {
        var activatedNames = new List<string>();
        foreach (var id in activated)
        {
            if (id == -1) continue;
            activatedNames.Add(Krills[id].FullName);
        }
        return [.. activatedNames];
    }
    public void LoadUnlocks(string[] unlocks)
    {
        _unlocked.Clear();
        foreach (var name in unlocks)
        {
            if (!ModContent.TryFind<Krill>(name, out var krill)) continue;
            _unlocked.Add(krill._id);
        }
    }
    public void LoadActivated(string[] activatedNames)
    {
        for (int i = 0; i < activated.Length; i++)
            activated[i] = -1;
        foreach (var name in activatedNames)
        {
            if (!ModContent.TryFind<Krill>(name, out var krill)) continue;
            activated[krill.Level - 1] = krill._id;
        }
    }
}
