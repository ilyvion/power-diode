using DevTools.Testing;

namespace PowerDiode.Tests;

[TestFixture(TestType.MainMenu)]
internal sealed class SettingsScribeTests
{
    private sealed class Empty : IExposable
    {
        public void ExposeData() { }
    }

    internal static Settings NonDefaultSettings()
    {
        var settings = new Settings { ReserveIsPercentage = true };
        settings.MinWattage.Value = 100f;
        settings.MaxWattage.Value = 3000f;
        settings.MinReserveWattDays.Value = 20f;
        settings.MaxReserveWattDays.Value = 400f;
        return settings;
    }

    [Test]
    public static void EveryFieldSurvivesARoundTrip()
    {
        var saved = NonDefaultSettings();
        var loaded = new Settings();

        ScribeRoundTrip.Load(ScribeRoundTrip.Save(saved), loaded);

        Expect.AreEqual(100f, loaded.MinWattage.Value);
        Expect.AreEqual(3000f, loaded.MaxWattage.Value);
        Expect.AreEqual(20f, loaded.MinReserveWattDays.Value);
        Expect.AreEqual(400f, loaded.MaxReserveWattDays.Value);
        Expect.IsTrue(loaded.ReserveIsPercentage);
    }

    [Test]
    public static void AnEmptySaveLoadsTheDefaults()
    {
        var loaded = NonDefaultSettings();

        ScribeRoundTrip.Load(ScribeRoundTrip.Save(new Empty()), loaded);

        Expect.AreEqual(Settings.DefaultMinWattage, loaded.MinWattage.Value);
        Expect.AreEqual(Settings.DefaultMaxWattage, loaded.MaxWattage.Value);
        Expect.AreEqual(Settings.DefaultMinReserveWattDays, loaded.MinReserveWattDays.Value);
        Expect.AreEqual(Settings.DefaultMaxReserveWattDays, loaded.MaxReserveWattDays.Value);
        Expect.IsFalse(loaded.ReserveIsPercentage);
    }
}
