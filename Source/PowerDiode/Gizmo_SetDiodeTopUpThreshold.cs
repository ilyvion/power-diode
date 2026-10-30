using ilyvion.Laboratory.UI;

namespace PowerDiode;

internal class Gizmo_SetDiodeTopUpThreshold : ThingGizmoSlider
{
    private readonly CompPowerDiodeFeed feed;

    protected override float Target
    {
        get => feed.TopUpThresholdPercent / 100f;
        set => feed.TopUpThresholdPercent = value * 100f;
    }

    protected override float ValuePercent => feed.SinkBatteryStoredPercent;

    protected override string Title => "PowerDiode.TopUpThresholdGizmoTitle".Translate();

    protected override bool IsDraggable => true;

    protected override string BarLabel =>
        "PowerDiode.PercentBarLabel".Translate(
            feed.TopUpThresholdPercent.ToString("F0", CultureInfo.InvariantCulture)
        );

    protected override int Increments =>
        DiodeSliderMath.Increments(100f, feed.Props.percentStepSize);

    protected override bool DraggingBar
    {
        get => feed.draggingTopUpBar;
        set => feed.draggingTopUpBar = value;
    }

    internal Gizmo_SetDiodeTopUpThreshold(CompPowerDiodeFeed feed)
        : base(feed.parent)
    {
        this.feed = feed;
    }

    protected override string GetTooltip() => "PowerDiode.TopUpThresholdTooltip".Translate();
}
