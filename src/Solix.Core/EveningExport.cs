namespace Solix.Core;

public static class EveningExport
{
    /// <summary>
    /// Watts to export on top of covering the house, or 0. Energy above the floor, less what the house still needs
    /// until the cheap-rate window, spread evenly over the time left. The need is the busiest recent evening from now
    /// when it's known, which shrinks to nothing by the window so the battery ends near the floor; otherwise the
    /// current load for the rest of the window.
    /// </summary>
    public static int ExtraW(ControllerOptions options, TimeOnly now, int socPercent, int houseLoadW, double? neededWh = null)
    {
        var export = options.EveningExport;
        var end = options.CheapRate.Start;
        if (!export.Enabled || !options.CheapRate.Enabled || socPercent <= export.FloorPercent) return 0;
        if (!InWindow(now, export.Start, end)) return 0;

        var hoursLeft = (end - now).TotalHours;
        if (hoursLeft <= 0) return 0;

        var need = neededWh ?? Math.Max(0, houseLoadW) * hoursLeft;
        var spareWh = (socPercent - export.FloorPercent) / 100.0 * options.BatteryCapacityWh - need;
        if (spareWh <= 0) return 0;

        var watts = (int)Math.Round(spareWh / hoursLeft);
        return watts < export.MinExportW ? 0 : watts;
    }

    private static bool InWindow(TimeOnly time, TimeOnly start, TimeOnly end) =>
        start <= end ? time >= start && time < end : time >= start || time < end;
}
