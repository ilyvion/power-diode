using ilyvion.Laboratory.UI;

namespace PowerDiode;

internal class Gizmo_SetDiodeOverflowThreshold : ThingGizmoSlider
{
    private readonly CompPowerDiodeFeed feed;

    protected override float Target
    {
        get => feed.OverflowThresholdPercent / 100f;
        set => feed.OverflowThresholdPercent = value * 100f;
    }

    protected override float ValuePercent => feed.SourceBatteryStoredPercent;

    protected override string Title => "PowerDiode.OverflowThresholdGizmoTitle".Translate();

    protected override bool IsDraggable => true;

    protected override string BarLabel =>
        "PowerDiode.PercentBarLabel".Translate(
            feed.OverflowThresholdPercent.ToString("F0", CultureInfo.InvariantCulture)
        );

    protected override int Increments =>
        DiodeSliderMath.Increments(100f, feed.Props.percentStepSize);

    protected override bool DraggingBar
    {
        get => feed.draggingOverflowBar;
        set => feed.draggingOverflowBar = value;
    }

    internal Gizmo_SetDiodeOverflowThreshold(CompPowerDiodeFeed feed)
        : base(feed.parent)
    {
        this.feed = feed;
    }

    protected override string GetTooltip() => "PowerDiode.OverflowThresholdTooltip".Translate();
}
