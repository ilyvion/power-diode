using ilyvion.Laboratory.UI;

namespace PowerDiode;

[HotSwappable]
internal class Settings : ModSettings
{
    internal const float DefaultMinWattage = 0f;
    internal const float DefaultMaxWattage = 5000f;
    internal const float DefaultMinReserveWattDays = 10f;
    internal const float DefaultMaxReserveWattDays = 500f;

    private const float WattageFieldCeiling = 1_000_000f;
    private const float ReserveWattDaysFieldCeiling = 1_000_000f;

    public readonly NumericField<float> MinWattage = new(DefaultMinWattage);
    public readonly NumericField<float> MaxWattage = new(DefaultMaxWattage);
    public readonly NumericField<float> MinReserveWattDays = new(DefaultMinReserveWattDays);
    public readonly NumericField<float> MaxReserveWattDays = new(DefaultMaxReserveWattDays);
    public bool ReserveIsPercentage;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref MinWattage.Value, "minWattage", DefaultMinWattage);
        Scribe_Values.Look(ref MaxWattage.Value, "maxWattage", DefaultMaxWattage);
        Scribe_Values.Look(
            ref MinReserveWattDays.Value,
            "minReserveWattDays",
            DefaultMinReserveWattDays
        );
        Scribe_Values.Look(
            ref MaxReserveWattDays.Value,
            "maxReserveWattDays",
            DefaultMaxReserveWattDays
        );
        Scribe_Values.Look(ref ReserveIsPercentage, "reserveIsPercentage");
    }

    public static void DoSettingsWindowContents(Rect inRect)
    {
        var settings = PowerDiodeMod.Settings;
        var listing = new Listing_Standard();
        listing.Begin(inRect);
        listing.verticalSpacing = 5f;

        _ = listing.Label("PowerDiode.Settings.WattageSectionLabel".Translate());
        settings.MinWattage.DrawLabeled(
            listing,
            "PowerDiode.Settings.MinWattage".Translate(),
            0f,
            settings.MaxWattage.Value
        );
        settings.MaxWattage.DrawLabeled(
            listing,
            "PowerDiode.Settings.MaxWattage".Translate(),
            settings.MinWattage.Value,
            WattageFieldCeiling
        );

        listing.Gap();

        _ = listing.Label("PowerDiode.Settings.ReserveSectionLabel".Translate());
        settings.MinReserveWattDays.DrawLabeled(
            listing,
            "PowerDiode.Settings.MinReserveWattDays".Translate(),
            0f,
            settings.MaxReserveWattDays.Value
        );
        settings.MaxReserveWattDays.DrawLabeled(
            listing,
            "PowerDiode.Settings.MaxReserveWattDays".Translate(),
            settings.MinReserveWattDays.Value,
            ReserveWattDaysFieldCeiling
        );
        listing.CheckboxLabeled(
            "PowerDiode.Settings.ReserveIsPercentage".Translate(),
            ref settings.ReserveIsPercentage,
            "PowerDiode.Settings.ReserveIsPercentageTooltip".Translate()
        );

        listing.End();
    }
}
