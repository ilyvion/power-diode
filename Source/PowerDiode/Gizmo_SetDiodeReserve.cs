using ilyvion.Laboratory.UI;

namespace PowerDiode;

internal class Gizmo_SetDiodeReserve : ThingGizmoSlider
{
    private readonly CompPowerDiodeFeed feed;

    private static bool IsPercentMode => PowerDiodeMod.Settings.ReserveIsPercentage;

    private static float MinWattDays => PowerDiodeMod.Settings.MinReserveWattDays.Value;
    private static float MaxWattDays => PowerDiodeMod.Settings.MaxReserveWattDays.Value;

    internal static bool IsShown =>
        IsPercentMode || DiodeSliderMath.HasRange(MinWattDays, MaxWattDays);

    protected override float Target
    {
        get =>
            IsPercentMode
                ? feed.ReservePercent / 100f
                : DiodeSliderMath.ToFraction(feed.ReserveWattDays, MinWattDays, MaxWattDays);
        set
        {
            if (IsPercentMode)
            {
                feed.ReservePercent = value * 100f;
            }
            else
            {
                feed.ReserveWattDays = DiodeSliderMath.FromFraction(
                    value,
                    MinWattDays,
                    MaxWattDays
                );
            }
        }
    }

    protected override float ValuePercent =>
        IsPercentMode
            ? feed.SourceBatteryStoredPercent
            : Mathf.Clamp01(
                DiodeSliderMath.ToFraction(
                    feed.SourceBatteryStoredWattDays,
                    MinWattDays,
                    MaxWattDays
                )
            );

    protected override string Title => "PowerDiode.ReserveGizmoTitle".Translate();

    protected override bool IsDraggable => true;

    protected override string BarLabel =>
        IsPercentMode
            ? "PowerDiode.PercentBarLabel".Translate(
                feed.ReservePercent.ToString("F0", CultureInfo.InvariantCulture)
            )
            : "PowerDiode.ReserveBarLabel".Translate(
                feed.ReserveWattDays.ToString("F0", CultureInfo.InvariantCulture)
            );

    protected override int Increments =>
        IsPercentMode
            ? DiodeSliderMath.Increments(100f, feed.Props.percentStepSize)
            : DiodeSliderMath.Increments(
                MaxWattDays - MinWattDays,
                feed.Props.reserveWattDaysStepSize
            );

    protected override bool DraggingBar
    {
        get => feed.draggingReserveBar;
        set => feed.draggingReserveBar = value;
    }

    internal Gizmo_SetDiodeReserve(CompPowerDiodeFeed feed)
        : base(feed.parent)
    {
        this.feed = feed;
    }

    protected override string GetTooltip() =>
        IsPercentMode
            ? "PowerDiode.ReservePercentTooltip".Translate()
            : "PowerDiode.ReserveTooltip".Translate();
}
