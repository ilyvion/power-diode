using DevTools.Testing;

namespace PowerDiode.Tests;

[TestFixture(TestType.Playing)]
internal sealed class ShortCircuitMapTests
{
    private readonly List<Thing> spawned = [];
    private readonly HashSet<Letter> previousLetters = [];
    private TimeSpeed previousTimeSpeed;

    private static Map Map => Find.CurrentMap;

    private static IntVec3 Origin => Map.Center;

    [SetUp]
    public void PauseTime()
    {
        previousTimeSpeed = Find.TickManager.CurTimeSpeed;
        Find.TickManager.CurTimeSpeed = TimeSpeed.Paused;
        previousLetters.Clear();
        previousLetters.UnionWith(Find.LetterStack.LettersListForReading);
    }

    [TearDown]
    public void CleanUp()
    {
        // The explosion only deals its damage once it ticks, so removing it here keeps it from
        // reaching later tests.
        foreach (var explosion in Map.listerThings.AllThings.OfType<Explosion>().ToList())
        {
            explosion.Destroy();
        }
        foreach (var thing in spawned)
        {
            if (!thing.Destroyed)
            {
                thing.Destroy();
            }
        }
        spawned.Clear();
        foreach (var letter in Find.LetterStack.LettersListForReading.ToList())
        {
            if (!previousLetters.Contains(letter))
            {
                Find.LetterStack.RemoveLetter(letter);
            }
        }
        Find.TickManager.CurTimeSpeed = previousTimeSpeed;
    }

    private Building Spawn(string defName, IntVec3 cell)
    {
        var building = (Building)
            GenSpawn.Spawn(
                ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed(defName)),
                cell,
                Map
            );
        spawned.Add(building);
        return building;
    }

    private sealed record Side(CompPowerBattery Battery, Building Conduit);

    private Side SpawnSide(IntVec3 batteryCell, IntVec3 conduitCell)
    {
        var battery = Spawn("Battery", batteryCell).GetComp<CompPowerBattery>();
        battery.SetStoredEnergyPct(1f);
        return new(battery, Spawn("PowerConduit", conduitCell));
    }

    // A paired diode with a full battery and a conduit on each side.
    private (Side Intake, Side Outlet) SpawnDiode()
    {
        var intake = SpawnSide(Origin + IntVec3.West, Origin + (IntVec3.West * 2));
        _ = Spawn("PowerDiode_DrawNode", Origin);
        var feed = Spawn("PowerDiode_FeedNode", Origin + IntVec3.East)
            .GetComp<CompPowerDiodeFeed>();
        var outlet = SpawnSide(Origin + (IntVec3.East * 2), Origin + (IntVec3.East * 3));
        Map.powerNetManager.UpdatePowerNetsAndConnections_First();

        Expect.IsNotNull(feed.Partner);
        Expect.ReferencesAreEqual(feed.Partner!.PowerTrader.PowerNet, intake.Battery.PowerNet);
        Expect.ReferencesAreEqual(feed.PowerTrader.PowerNet, outlet.Battery.PowerNet);
        return (intake, outlet);
    }

    private static void ShortCircuit(Building conduit)
    {
        Expect.IsTrue(
            ShortCircuitUtility.GetShortCircuitablePowerConduits(Map).ToList().Contains(conduit),
            "conduit can short-circuit"
        );
        ShortCircuitUtility.DoShortCircuit(conduit);
    }

    private static void ExpectOnlyFirstSideDischarged(Side first, Side second)
    {
        ShortCircuit(first.Conduit);

        Expect.AreEqual(0f, first.Battery.StoredEnergy, "short-circuited side's battery");
        Expect.AreEqual(
            second.Battery.Props.storedEnergyMax,
            second.Battery.StoredEnergy,
            "other side's battery"
        );
    }

    [Test]
    public void ShortCircuitOnTheIntakeSideLeavesTheOutletSideCharged()
    {
        var (intake, outlet) = SpawnDiode();

        ExpectOnlyFirstSideDischarged(intake, outlet);
    }

    [Test]
    public void ShortCircuitOnTheOutletSideLeavesTheIntakeSideCharged()
    {
        var (intake, outlet) = SpawnDiode();

        ExpectOnlyFirstSideDischarged(outlet, intake);
    }

    [Test]
    public void ShortCircuitDischargesBothSidesWhenOtherWiringJoinsThem()
    {
        var (intake, outlet) = SpawnDiode();
        // These connect the upper cells of the two batteries.
        _ = Spawn("PowerConduit", Origin + IntVec3.North);
        _ = Spawn("PowerConduit", Origin + IntVec3.East + IntVec3.North);
        Map.powerNetManager.UpdatePowerNetsAndConnections_First();
        Expect.ReferencesAreEqual(intake.Battery.PowerNet, outlet.Battery.PowerNet);

        ShortCircuit(intake.Conduit);

        Expect.AreEqual(0f, intake.Battery.StoredEnergy, "intake side's battery");
        Expect.AreEqual(0f, outlet.Battery.StoredEnergy, "outlet side's battery");
    }
}
