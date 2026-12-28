// <copyright file="TeleworkPdf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>The printed telework summary: one line per month, the limits, the telework dates, the signatures and the notice.</summary>
internal static class TeleworkPdf
{
    private const string Prefix = "TOOLS.TELEWORK.";
    private const string SignatureLine = "______________________________";

    /// <summary>Renders the telework summary.</summary>
    /// <param name="renderer">The tabular PDF renderer.</param>
    /// <param name="texts">The translated labels.</param>
    /// <param name="input">What was entered.</param>
    /// <param name="result">The calculation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public static async Task<LedgerExportFile> RenderAsync(
        ITabularPdfRenderer renderer,
        ToolTexts texts,
        TeleworkInput input,
        TeleworkDto result,
        CancellationToken cancellationToken)
    {
        Task<string> Label(string key) => texts.GetAsync(Prefix + key, cancellationToken);

        var year = result.Year.ToString(CultureInfo.InvariantCulture);
        var title = await Label("PDF_TITLE").ConfigureAwait(false) + " " + year;
        List<string> people = [];
        if (!string.IsNullOrWhiteSpace(input.Name))
        {
            people.Add(await Label("NAME").ConfigureAwait(false) + ": " + ToolPdfText.Clean(input.Name.Trim()));
        }

        if (!string.IsNullOrWhiteSpace(input.Employer))
        {
            people.Add(await Label("EMPLOYER").ConfigureAwait(false) + ": " + ToolPdfText.Clean(input.Employer.Trim()));
        }

        string[] headers =
        [
            await Label("COL_MONTH").ConfigureAwait(false),
            await Label("COL_WORK").ConfigureAwait(false),
            await Label("KIND_OFFICE").ConfigureAwait(false),
            await Label("KIND_HOME").ConfigureAwait(false),
            await Label("KIND_HALF").ConfigureAwait(false),
            await Label("KIND_TRIP").ConfigureAwait(false),
            await Label("KIND_OFF").ConfigureAwait(false),
            await Label("COL_SHARE").ConfigureAwait(false),
        ];

        List<IReadOnlyList<string>> rows = [.. result.Months.Select(month => Row(month.Month!.Value.ToString("00", CultureInfo.InvariantCulture), month))];
        rows.Add(Row(await Label("TOTAL").ConfigureAwait(false), result.Totals));

        var totals = result.Totals;
        List<string> footer =
        [
            await Label("SHARE").ConfigureAwait(false) + ": " + Percent(totals.SharePercent) + " ("
                + await Label("TAX_LIMIT").ConfigureAwait(false) + " " + Percent(result.Rules.TaxLimitPercent) + ", "
                + await Label("SOCIAL_LIMIT").ConfigureAwait(false) + " " + Percent(result.Rules.SocialSecurityThresholdPercent) + ")",
            await Label("WORK_TIME").ConfigureAwait(false) + ": " + ToolPdfText.Number(totals.WorkHours) + " h",
            await Label("HOME_TIME").ConfigureAwait(false) + ": " + ToolPdfText.Number(totals.HomeHours) + " h",
            await Label(result.DaysLeft >= 0 ? "DAYS_LEFT" : "DAYS_OVER").ConfigureAwait(false) + ": "
                + ToolPdfText.Number(Math.Abs(result.DaysLeft)),
            await Label("TRIPS").ConfigureAwait(false) + ": " + totals.TripDays.ToString(CultureInfo.InvariantCulture) + " / "
                + result.Rules.MaximumNonReturnDays.ToString(CultureInfo.InvariantCulture),
            string.Empty,
            await Label("DATES").ConfigureAwait(false) + ":",
        ];

        foreach (var month in result.Calendar
            .Where(d => string.Equals(d.Kind, TeleworkDayKinds.Home, StringComparison.Ordinal)
                || string.Equals(d.Kind, TeleworkDayKinds.Half, StringComparison.Ordinal))
            .GroupBy(d => d.Date.Month))
        {
            var dates = string.Join(
                ", ",
                month.Select(d => d.Date.Day.ToString(CultureInfo.InvariantCulture)
                    + (string.Equals(d.Kind, TeleworkDayKinds.Half, StringComparison.Ordinal) ? " (\u00BD)" : string.Empty)));
            footer.AddRange(ToolPdfText.Wrap(month.Key.ToString("00", CultureInfo.InvariantCulture) + "/" + year + ": " + dates));
        }

        footer.Add(string.Empty);
        footer.Add(await Label("SIGNATURE_EMPLOYEE").ConfigureAwait(false) + ": " + SignatureLine);
        footer.Add(string.Empty);
        footer.Add(await Label("SIGNATURE_EMPLOYER").ConfigureAwait(false) + ": " + SignatureLine);
        footer.Add(string.Empty);
        footer.AddRange(ToolPdfText.Wrap(await Label("NOTICE").ConfigureAwait(false)));

        var document = new TabularPdfDocument(title, string.Join("   ", people), headers, rows, footer);
        var bytes = await renderer.RenderAsync(document, 1, cancellationToken).ConfigureAwait(false);
        return new LedgerExportFile(bytes, "application/pdf", "telework-" + year + ".pdf");
    }

    private static string Percent(decimal? value) => value is { } share ? ToolPdfText.Number(share) + " %" : "-";

    private static string[] Row(string label, TeleworkTotalsDto totals) =>
    [
        label,
        Count(totals.WorkDays),
        Count(totals.OfficeDays),
        Count(totals.HomeDays),
        Count(totals.HalfDays),
        Count(totals.TripDays),
        Count(totals.OffDays),
        Percent(totals.SharePercent),
    ];

    private static string Count(int value) => value.ToString(CultureInfo.InvariantCulture);
}
