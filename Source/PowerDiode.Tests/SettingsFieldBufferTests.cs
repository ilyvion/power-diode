using DevTools.Testing;

namespace PowerDiode.Tests;

[TestFixture(TestType.MainMenu)]
internal sealed class SettingsFieldBufferTests
{
    // Regression guard: the settings window's text fields used to keep showing the default values
    // after a restart.
    [Test]
    public static void LoadingSettingsRefreshesTheTextFields()
    {
        var saved = SettingsScribeTests.NonDefaultSettings();
        var loaded = new Settings();
        _ = loaded.MaxWattage.Buffer;

        ScribeRoundTrip.Load(ScribeRoundTrip.Save(saved), loaded);

        Expect.AreEqual(100f.ToString(CultureInfo.CurrentCulture), loaded.MinWattage.Buffer);
        Expect.AreEqual(3000f.ToString(CultureInfo.CurrentCulture), loaded.MaxWattage.Buffer);
        Expect.AreEqual(20f.ToString(CultureInfo.CurrentCulture), loaded.MinReserveWattDays.Buffer);
        Expect.AreEqual(
            400f.ToString(CultureInfo.CurrentCulture),
            loaded.MaxReserveWattDays.Buffer
        );
    }
}
