using System.Collections.Generic;

namespace CultOfComfort.Simulation.Base;

/// <summary>What an errand asks for. Build, upgrade and Hearth goals read the village; the others are events.</summary>
public enum ErrandGoal
{
    /// <summary>Have <c>Target</c> finished buildings of <c>Type</c>.</summary>
    Build,

    /// <summary>Collect from a building (of <c>Type</c>, when given). Retired with auto-collect: kept so old books still read.</summary>
    Collect,

    /// <summary>Have a <c>Type</c> at level <c>Target</c> or more.</summary>
    UpgradeTo,

    /// <summary>Have the Hearth at level <c>Target</c> or more.</summary>
    HearthLevel,

    /// <summary>Have <c>Target</c> buildings of <c>Type</c> standing on the raiders' road.</summary>
    BuildOnRoad,

    /// <summary>See a Night through, whatever the result.</summary>
    SurviveNight,

    /// <summary>Win a Night with <c>Target</c> stars or more.</summary>
    WinRaid,

    /// <summary>Have a missionary out, or influence somewhere in the Marchlands.</summary>
    SendMissionary,

    /// <summary>Be Patron of <c>Target</c> places in the Marchlands.</summary>
    Patron,

    /// <summary>Have <c>Target</c> studies finished.</summary>
    Study,

    /// <summary>Meet the nosy locals: the micro-raid of the first minutes (spec 2026-11-17 fun first, E1).</summary>
    MicroRaid,
}

/// <summary>One of the Prophet's errands: a goal and the reward paid when it is claimed.</summary>
/// <param name="Or">A build errand with a choice (spec 2026-11-17 fun first, E2): this type counts too, the same reward either way.</param>
public sealed record Errand(string Id, string Text, ErrandGoal Goal, BuildingType? Type, int Target, ResourceBag Reward, BuildingType? Or = null)
{
    public bool IsEvent => Goal is ErrandGoal.Collect or ErrandGoal.SurviveNight or ErrandGoal.WinRaid or ErrandGoal.MicroRaid;
}

/// <summary>The current errand as the client shows it.</summary>
public sealed record ErrandView(int Index, int Count, string Id, string Text, int Progress, int Target, bool Done, ResourceBag Reward,
    ErrandGoal Goal = ErrandGoal.Build, BuildingType? Type = null, BuildingType? Or = null);

/// <summary>
/// The Prophet's errands (spec 2026-10-13 first-hour arc): an ordered chain that walks a new cult from its first
/// Woodcutter to Hearth 3. The Hearth 1 rewards bridge the 600 Timber of Hearth 2, so it comes around minute 20.
/// </summary>
public sealed record ErrandBook(string Version, IReadOnlyList<Errand> Errands)
{
    // Spec 2026-10-16 first day: the defences come before the first Night, and the middle (Hearth 2 → 3) has errands of
    // 10–30 minutes. Defence errands repay what they cost, so the tutorial keeps its clock.
    // Spec 2026-11-17 fun first, E: a fight inside three minutes (the nosy locals), then the Chute, then two errands with a
    // choice, the same reward either way, and the first Night. Was errands-2026.10.16: five builds in a row before a fight.
    // errands-2026.11.19: the systems arrive with the Hearth (owner, after the reviewer's playtest: "too many systems at
    // once"): Lands at Hearth 2, Research at Hearth 3, so the study errand moved after "hearth-3".
    // errands-2026.12.08 (0.3.0): bigger Timber rewards from Hearth 2 to 3 (hearth-2, road-gate, the three upgrades), so
    // Hearth 3 comes within the first two hours of play (pace bot: 2.1 h, was 12.1 h). Same ids, same order.
    public static ErrandBook Default { get; } = new("errands-2026.12.08", new Errand[]
    {
        new("woodcutter", "Build a Woodcutter's Lean-to. Comfort starts with firewood.", ErrandGoal.Build, BuildingType.Woodcutter, 1, new ResourceBag(50, 0, 0, 0)),
        new("micro-raid", "Four nosy locals are poking at your Lean-to. Go and meet them: walk the Prophet out, and give them the Voice.", ErrandGoal.MicroRaid, null, 1, new ResourceBag(60, 0, 20, 0)),
        new("slurry-chute", "Put a Slurry Chute right beside the raiders' road. Mud is a defence.", ErrandGoal.Build, BuildingType.SlurryChute, 1, new ResourceBag(20, 0, 50, 0)),
        new("cottage", "Build a Cottage (two more seekers) or a Storage Hut (room for the Timber). Your call.", ErrandGoal.Build, BuildingType.Cottage, 1, new ResourceBag(100, 0, 0, 0), Or: BuildingType.StorageHut),
        new("peat-cut", "Build a Peat Cut (warmth: no Peat, no work) or a Cultist Hut (Devotion). Your call.", ErrandGoal.Build, BuildingType.PeatCut, 1, new ResourceBag(40, 40, 0, 20), Or: BuildingType.CultistHut),
        new("first-night", "Light the Lamps and see your first Night through.", ErrandGoal.SurviveNight, null, 1, new ResourceBag(100, 0, 40, 0)),
        new("hearth-2", "Raise the Hearth to level 2.", ErrandGoal.HearthLevel, BuildingType.Hearth, 2, new ResourceBag(200, 0, 0, 30)),
        new("missionary", "Open Lands and send a preacher to a place nearby. The muddy ones listen best.", ErrandGoal.SendMissionary, null, 1, new ResourceBag(100, 0, 0, 20)),
        new("midden-sorter", "Build a Midden Sorter. Scrap, from rubbish. Keep it away from the homes: it smells.", ErrandGoal.Build, BuildingType.MiddenSorter, 1, new ResourceBag(100, 0, 0, 0)),
        new("sapling-flinger", "Build a Sapling Flinger beside the road. Mud slows them; saplings hit them.", ErrandGoal.Build, BuildingType.SaplingFlinger, 1, new ResourceBag(40, 0, 70, 0)),
        new("road-gate", "Build a Gate across the raiders' road. They knock; the Flinger answers.", ErrandGoal.BuildOnRoad, BuildingType.Gate, 1, new ResourceBag(150, 0, 10, 0)),
        new("woodcutter-2", "Upgrade a Woodcutter's Lean-to to level 2.", ErrandGoal.UpgradeTo, BuildingType.Woodcutter, 2, new ResourceBag(300, 0, 0, 0)),
        new("cultist-hut-2", "Upgrade a Cultist Hut to level 2. More Devotion, and more cultists out at Night.", ErrandGoal.UpgradeTo, BuildingType.CultistHut, 2, new ResourceBag(300, 30, 0, 0)),
        new("peat-cut-2", "Upgrade a Peat Cut to level 2. Winter is a rumour, but a loud one.", ErrandGoal.UpgradeTo, BuildingType.PeatCut, 2, new ResourceBag(250, 50, 0, 0)),
        new("hearth-3", "Raise the Hearth to level 3.", ErrandGoal.HearthLevel, BuildingType.Hearth, 3, new ResourceBag(0, 0, 0, 50)),
        new("study", "Open Research and study something from the car's manual.", ErrandGoal.Study, null, 1, new ResourceBag(0, 30, 30, 0)),
        new("cistern", "Build a Cistern. More water for the sluice.", ErrandGoal.Build, BuildingType.Cistern, 1, new ResourceBag(0, 0, 60, 0)),
        new("study-2", "Finish a second study. Another room of the manual, perhaps.", ErrandGoal.Study, null, 2, new ResourceBag(100, 0, 40, 0)),
        new("patron", "Become Patron of a place in the Marchlands (40% faith). Mind Wulfric's temper.", ErrandGoal.Patron, null, 1, new ResourceBag(0, 0, 0, 60)),
        new("win-raid", "Win a Night with 2 stars or more. (After a Night the Authority sulks for a few hours.)", ErrandGoal.WinRaid, null, 2, new ResourceBag(0, 0, 100, 0)),
        // Spec 2026-10-16 hearth four: the Comfort Era.
        new("beehive", "Build a Beehive. Bees: Devotion that nobody has to make.", ErrandGoal.Build, BuildingType.Beehive, 1, new ResourceBag(60, 0, 0, 0)),
        new("hearth-4", "Raise the Hearth to level 4. The Comfort Era, at last.", ErrandGoal.HearthLevel, BuildingType.Hearth, 4, new ResourceBag(0, 0, 0, 100)),
        new("sauna", "Build a Sauna. Hot stones, a bucket, and twigs. Trust him.", ErrandGoal.Build, BuildingType.Sauna, 1, new ResourceBag(300, 100, 0, 0)),
        new("pressure-sluice", "Put a Pressure Sluice right beside the raiders' road. Water, but rude.", ErrandGoal.Build, BuildingType.PressureSluice, 1, new ResourceBag(100, 0, 100, 0)),
        new("blacksmith", "Build a Blacksmith. Scrap, by the hammerful.", ErrandGoal.Build, BuildingType.Blacksmith, 1, new ResourceBag(300, 0, 100, 0)),
        // 2026-10-20 across the river.
        new("guardhouse", "Build a Guardhouse. Wardens on the towers, or out with brooms.", ErrandGoal.Build, BuildingType.Guardhouse, 1, new ResourceBag(200, 0, 100, 0)),
        new("hearth-5", "Raise the Hearth to level 5. The far bank is waiting, and so is the stone circle.", ErrandGoal.HearthLevel, BuildingType.Hearth, 5, new ResourceBag(0, 0, 0, 200)),
        new("comfy-altar", "Cross the river and set the Comfy Altar in the middle of the stone circle.", ErrandGoal.Build, BuildingType.ComfyAltar, 1, new ResourceBag(1000, 0, 500, 200)),
    });

    /// <summary>
    /// The order of errands-2026.10.3, for saves from before the errand's id was stored (they held only a position):
    /// the position is read through this to the id, so a player keeps the errand they were on.
    /// </summary>
    public static IReadOnlyList<string> LegacyOrder { get; } = new[]
    {
        "woodcutter", "storage-hut", "cottage", "peat-cut", "cultist-hut", "first-night", "hearth-2", "missionary", "study",
        "slurry-chute", "road-gate", "woodcutter-2", "cistern", "patron", "hearth-3", "win-raid",
    };

    /// <summary>
    /// Errands this book folded into others (errands-2026.11.18): a save on one of them carries on with the errand that
    /// took it in, rather than finding the chain done.
    /// </summary>
    public static IReadOnlyDictionary<string, string> Folded { get; } = new Dictionary<string, string>
    {
        ["storage-hut"] = "cottage",
        ["cultist-hut"] = "peat-cut",
    };

    /// <summary>Where a saved errand is in this book: by id when the save has one, else through <see cref="LegacyOrder"/>.</summary>
    public int IndexOf(string? id, int legacyIndex)
    {
        id ??= legacyIndex >= 0 && legacyIndex < LegacyOrder.Count ? LegacyOrder[legacyIndex] : null;
        if (id != null && Folded.TryGetValue(id, out var into))
        {
            id = into;
        }
        if (id == null)
        {
            return legacyIndex >= LegacyOrder.Count ? Errands.Count : 0; // past the old end: all done
        }

        for (var i = 0; i < Errands.Count; i++)
        {
            if (Errands[i].Id == id)
            {
                return i;
            }
        }

        return Errands.Count; // an errand this book no longer has: treat the chain as done
    }
}
