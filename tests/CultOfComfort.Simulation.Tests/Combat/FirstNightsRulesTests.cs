using CultOfComfort.Simulation.Base;
using CultOfComfort.Simulation.Combat;
using CultOfComfort.Simulation.Grid;

namespace CultOfComfort.Simulation.Tests.Combat;

/// <summary>Rules 2 (0.3.0, first-session fixes): on the first Nights the breather waits for a boon.</summary>
public class FirstNightsRulesTests
{
    private static BattleSetup Setup(bool wait = true, IReadOnlyList<PlayerInput>? inputs = null, int rules = Battle.FirstNightsRules) =>
        new(TestLayouts.Fortified(), 42, 6, 3, inputs ?? [])
        {
            Rules = rules,
            Objective = NightObjective.ProphetNeverSwoons,
            WaitForBoon = wait,
        };

    private static List<BattleEvent> RunToEnd(Battle battle, Func<Battle, BattleEvent, bool>? act = null)
    {
        var events = new List<BattleEvent>();
        while (!battle.IsFinished)
        {
            battle.Step();
            foreach (var e in battle.LastTickEvents)
            {
                events.Add(e);
                if (act != null && act(battle, e))
                {
                    act = null;
                }
            }
        }

        return events;
    }

    [Fact]
    public void Step_Rules2Waiting_TheGapHasNoCountdownUntilABoonIsPicked()
    {
        // Arrange
        var battle = new Battle(Setup());
        while (!battle.IsGapOpen)
        {
            battle.Step();
        }

        var opened = battle.Tick;

        // Act — far longer than the 15-second breather.
        for (var i = 0; i < Battle.GapTicks * 3; i++)
        {
            battle.Step();
        }

        // Assert
        battle.IsWaitingForBoon.Should().BeTrue();
        battle.CurrentWave.Should().Be(1, "the second wave waits for the pick");
        battle.WaitedTicks.Should().BeGreaterThanOrEqualTo(Battle.GapTicks * 3);
        battle.GapOpenedAtTick.Should().Be(opened - 1);
    }

    [Fact]
    public void Intervene_PickBoonWhileWaiting_TheWaveComesShortlyAfter()
    {
        // Arrange — wait 40 seconds in the first breather, then pick.
        var battle = new Battle(Setup());
        var events = new List<BattleEvent>();
        var pickedAt = -1;

        // Act
        while (!battle.IsFinished)
        {
            if (pickedAt < 0 && battle.IsWaitingForBoon && battle.Tick - battle.GapOpenedAtTick >= 40 * 20)
            {
                pickedAt = battle.Tick;
                battle.Intervene(PlayerActionType.PickBoon, new GridPosition(0, 0));
            }

            battle.Step();
            events.AddRange(battle.LastTickEvents);
        }

        // Assert
        events.OfType<WaveGap>().First().WaitsForPick.Should().BeTrue();
        var wave2 = events.OfType<WaveStarted>().Single(w => w.Wave == 2);
        wave2.Tick.Should().BeInRange(pickedAt, pickedAt + Battle.PickedLeadTicks + 1);
    }

    [Fact]
    public void Simulate_WaitingNoInputs_ACappedWaitAndTheClockStandsStill()
    {
        // Act — nobody picks: each breather waits its longest, and the five minutes count only the fighting.
        var battle = new Battle(Setup());
        var events = RunToEnd(battle);

        // Assert
        events.OfType<WaveStarted>().Select(w => w.Wave).Should().Equal(1, 2, 3);
        var gap = events.OfType<WaveGap>().First();
        events.OfType<WaveStarted>().Single(w => w.Wave == 2).Tick.Should().Be(gap.Tick + Battle.BoonWaitMaxTicks);
        battle.Result!.TicksElapsed.Should().BeGreaterThan(Battle.BoonWaitMaxTicks * 2, "the waits don't eat the Night's clock");
        battle.Enemies.Should().OnlyContain(e => !e.IsActive, "the Night ended because the road was cleared, not on the clock");
    }

    [Fact]
    public void Simulate_Rules2WithPicks_ReplaysToTheSameHash()
    {
        // Arrange — fight live once (each boon picked 25 s into its breather), then replay the log.
        var live = new Battle(Setup(inputs: [new PlayerInput(0, PlayerActionType.MoveLeader, new GridPosition(5, 2))]));
        var picks = 0;
        while (!live.IsFinished)
        {
            if (live.IsWaitingForBoon && live.Tick - live.GapOpenedAtTick == 25 * 20)
            {
                live.Intervene(PlayerActionType.PickBoon, new GridPosition(picks++ % 3, 0));
            }

            live.Step();
        }

        // Act
        var replay = Battle.Simulate(Setup(inputs: live.InputLog.ToList()));

        // Assert
        picks.Should().Be(2);
        replay.Should().Be(live.Result);
    }

    [Fact]
    public void Simulate_Rules2WithoutWait_SameAsRules1()
    {
        // Act — while away (or after the first Nights) rules 2 fights like rules 1.
        var rules2 = Battle.Simulate(Setup(wait: false));
        var rules1 = Battle.Simulate(Setup(wait: false, rules: Battle.FunFirstRules));

        // Assert
        rules2.Stars.Should().Be(rules1.Stars);
        rules2.TicksElapsed.Should().Be(rules1.TicksElapsed);
        rules2.HearthHealth.Should().Be(rules1.HearthHealth);
    }

    [Fact]
    public void Simulate_Rules1_WaitForBoonIgnored()
    {
        // Act — a Night planned by rules 1 replays as it always did, whatever the flag says.
        var flagged = Battle.Simulate(Setup(wait: true, rules: Battle.FunFirstRules));
        var plain = Battle.Simulate(Setup(wait: false, rules: Battle.FunFirstRules));

        // Assert
        flagged.Should().Be(plain);
    }

    [Theory]
    [InlineData(1, Battle.FirstNightsRules, true)]
    [InlineData(3, Battle.FirstNightsRules, true)]
    [InlineData(4, Battle.FirstNightsRules, false)]
    [InlineData(1, Battle.FunFirstRules, false)]
    public void ToBattleSetup_TheFirstNightsByRules2_WaitForTheBoon(int night, int rules, bool waits)
    {
        // Arrange
        var plan = new NightPlan(night, 7, 12, 3, 0, false, Array.Empty<PlacedTower>(), Array.Empty<GridPosition>(),
            Array.Empty<PlacedStructure>(), 1, Rules: rules);

        // Act
        var setup = plan.ToBattleSetup(VillageMap.Demo, Array.Empty<PlayerInput>());

        // Assert
        setup.WaitForBoon.Should().Be(waits);
    }
}
