using DevTools.Testing;

namespace PowerDiode.Tests;

[TestFixture(TestType.MainMenu)]
internal sealed class SliderGizmoVisibilityTests
{
    private float originalMinWattage;
    private float originalMaxWattage;
    private float originalMinReserve;
    private float originalMaxReserve;
    private bool originalReserveIsPercentage;

    [SetUp]
    public void SaveSettings()
    {
        var settings = PowerDiodeMod.Settings;
        originalMinWattage = settings.MinWattage.Value;
        originalMaxWattage = settings.MaxWattage.Value;
        originalMinReserve = settings.MinReserveWattDays.Value;
        originalMaxReserve = settings.MaxReserveWattDays.Value;
        originalReserveIsPercentage = settings.ReserveIsPercentage;
    }

    [TearDown]
    public void RestoreSettings()
    {
        var settings = PowerDiodeMod.Settings;
        settings.MinWattage.Value = originalMinWattage;
        settings.MaxWattage.Value = originalMaxWattage;
        settings.MinReserveWattDays.Value = originalMinReserve;
        settings.MaxReserveWattDays.Value = originalMaxReserve;
        settings.ReserveIsPercentage = originalReserveIsPercentage;
    }

    // Built without PostMake/ID, as in CompPowerDiodeFeedSettingsTests. The feed gets a partner
    // so CompGetGizmosExtra skips the link gizmo, which is the only part that needs a map.
    private static CompPowerDiodeFeed MakePairedFeedComp()
    {
        var feed = MakeBuilding("PowerDiode_FeedNode").GetComp<CompPowerDiodeFeed>();
        feed.Partner = MakeBuilding("PowerDiode_DrawNode").GetComp<CompPowerDiodeDraw>();
        return feed;
    }

    private static Building MakeBuilding(string defName)
    {
        var def = DefDatabase<ThingDef>.GetNamed(defName);
        var building = ActivatorUtility.CreateInstance<Building>(def.thingClass);
        building.def = def;
        building.InitializeComps();
        return building;
    }

    [Test]
    public static void WattageSliderIsHiddenWhenMinEqualsMax()
    {
        var settings = PowerDiodeMod.Settings;
        var feed = MakePairedFeedComp();

        settings.MinWattage.Value = 0f;
        settings.MaxWattage.Value = 5000f;
        Expect.IsTrue(feed.CompGetGizmosExtra().OfType<Gizmo_SetDiodeWattage>().Any());

        settings.MinWattage.Value = 1000f;
        settings.MaxWattage.Value = 1000f;
        Expect.IsFalse(feed.CompGetGizmosExtra().OfType<Gizmo_SetDiodeWattage>().Any());
    }

    [Test]
    public static void ReserveSliderIsHiddenWhenMinEqualsMaxInWattDayMode()
    {
        var settings = PowerDiodeMod.Settings;
        var feed = MakePairedFeedComp();
        feed.OperatingMode = PowerDiodeOperatingMode.OneWayValve;
        settings.ReserveIsPercentage = false;

        settings.MinReserveWattDays.Value = 10f;
        settings.MaxReserveWattDays.Value = 500f;
        Expect.IsTrue(feed.CompGetGizmosExtra().OfType<Gizmo_SetDiodeReserve>().Any());

        settings.MinReserveWattDays.Value = 50f;
        settings.MaxReserveWattDays.Value = 50f;
        Expect.IsFalse(feed.CompGetGizmosExtra().OfType<Gizmo_SetDiodeReserve>().Any());
    }

    [Test]
    public static void ReserveSliderIsShownInPercentModeEvenWhenWattDayMinEqualsMax()
    {
        var settings = PowerDiodeMod.Settings;
        var feed = MakePairedFeedComp();
        feed.OperatingMode = PowerDiodeOperatingMode.OneWayValve;
        settings.ReserveIsPercentage = true;
        settings.MinReserveWattDays.Value = 50f;
        settings.MaxReserveWattDays.Value = 50f;

        Expect.IsTrue(feed.CompGetGizmosExtra().OfType<Gizmo_SetDiodeReserve>().Any());
    }
}
