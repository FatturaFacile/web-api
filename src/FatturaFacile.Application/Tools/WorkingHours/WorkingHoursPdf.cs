// <copyright file="WorkingHoursPdf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>The printed timesheet: one line per day, the totals, the pay, the signatures and the notice.</summary>
internal static class WorkingHoursPdf
{
    private const string Prefix = "TOOLS.WORKING_HOURS.";
    private const string DateFormat = "dd.MM.yyyy";
    private const string SignatureLine = "______________________________";

    /// <summary>Renders the timesheet.</summary>
    /// <param name="renderer">The tabular PDF renderer.</param>
    /// <param name="texts">The translated labels.</param>
    /// <param name="input">What was entered.</param>
    /// <param name="result">The calculation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public static async Task<LedgerExportFile> RenderAsync(
        ITabularPdfRenderer renderer,
        ToolTexts texts,
        WorkingHoursInput input,
        WorkingHoursDto result,
        CancellationToken cancellationToken)
    {
        Task<string> Label(string key) => texts.GetAsync(Prefix + key, cancellationToken);

        var period = Format(result.From) + " - " + Format(result.To);
        var title = await Label("PDF_TITLE").ConfigureAwait(false) + " " + period;
        var subtitle = string.Join(
            "   ",
            Named(await Label("NAME").ConfigureAwait(false), input.Name),
            Named(await Label("EMPLOYER").ConfigureAwait(false), input.Employer)).Trim();
        string[] headers =
        [
            await Label("DAY").ConfigureAwait(false),
            await Label("START").ConfigureAwait(false),
            await Label("END").ConfigureAwait(false),
            await Label("PAUSE").ConfigureAwait(false),
            await Label("HOURS").ConfigureAwait(false),
        ];

        var entries = (input.Days ?? []).Where(d => d.Date is not null).ToDictionary(d => d.Date!.Value);
        List<IReadOnlyList<string>> rows = [.. result.Days.Select(day => Row(day, entries.GetValueOrDefault(day.Date)))];

        List<string> footer =
        [
            await Label("TOTAL").ConfigureAwait(false) + ": " + ToolPdfText.Duration(result.TotalMinutes) + " ("
                + ToolPdfText.Number(result.TotalDecimalHours) + " h)",
        ];
        if (result.TargetMinutes is { } target && result.BalanceMinutes is { } balance)
        {
            footer.Add(await Label("TARGET").ConfigureAwait(false) + ": " + ToolPdfText.Duration(target));
            footer.Add(await Label(balance >= 0 ? "OVERTIME" : "MISSING").ConfigureAwait(false) + ": " + ToolPdfText.Duration(Math.Abs(balance)));
        }

        if (result.Wage is { } wage)
        {
            footer.Add(string.Empty);
            footer.Add(await Label("BASE").ConfigureAwait(false) + " (" + ToolPdfText.Duration(result.TotalMinutes) + " h x "
                + ToolPdfText.Money(wage.HourlyRate) + "): CHF " + ToolPdfText.Money(wage.Base));
            footer.Add(Supplement(await Label("VACATION").ConfigureAwait(false), wage.VacationPercent, wage.Vacation));
            footer.Add(Supplement(await Label("HOLIDAY").ConfigureAwait(false), wage.HolidayPercent, wage.Holiday));
            footer.Add(Supplement(await Label("THIRTEENTH").ConfigureAwait(false), wage.ThirteenthPercent, wage.Thirteenth));
            footer.Add(await Label("GROSS").ConfigureAwait(false) + ": CHF " + ToolPdfText.Money(wage.Gross));
        }

        footer.Add(string.Empty);
        footer.Add(await Label("SIGNATURE_EMPLOYEE").ConfigureAwait(false) + ": " + SignatureLine);
        footer.Add(string.Empty);
        footer.Add(await Label("SIGNATURE_EMPLOYER").ConfigureAwait(false) + ": " + SignatureLine);
        footer.Add(string.Empty);
        footer.AddRange(ToolPdfText.Wrap(await Label("DISCLAIMER").ConfigureAwait(false)));

        var document = new TabularPdfDocument(title, subtitle, headers, rows, footer);
        var bytes = await renderer.RenderAsync(document, 1, cancellationToken).ConfigureAwait(false);
        var fileName = "working-hours-" + result.From.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".pdf";
        return new LedgerExportFile(bytes, "application/pdf", fileName);
    }

    private static string Format(DateOnly date) => date.ToString(DateFormat, CultureInfo.InvariantCulture);

    private static string[] Row(WorkingHoursDayDto day, WorkingHoursDayInput? entry) =>
    [
        Format(day.Date),
        entry?.Start ?? "-",
        entry?.End ?? "-",
        entry?.PauseMinutes?.ToString(CultureInfo.InvariantCulture) ?? "-",
        day.Minutes is { } minutes ? ToolPdfText.Duration(minutes) : "-",
    ];

    private static string Named(string label, string? value) =>
        string.IsNullOrWhiteSpace(value) ? string.Empty : label + ": " + ToolPdfText.Clean(value.Trim());

    private static string Supplement(string label, decimal percent, decimal amount) =>
        label + " (" + ToolPdfText.Number(percent) + " %): CHF " + ToolPdfText.Money(amount);
}
