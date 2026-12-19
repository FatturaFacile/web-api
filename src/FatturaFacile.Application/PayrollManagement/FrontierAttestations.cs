// <copyright file="FrontierAttestations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The data and the PDF of the border return attestation: days in Switzerland, remote days in Italy and the compliance with the daily return.</summary>
/// <param name="frontier">The frontier profiles.</param>
/// <param name="telework">The teleworking ledger.</param>
/// <param name="labels">The labels of the documents.</param>
/// <param name="pdf">The tabular PDF renderer.</param>
public sealed class FrontierAttestations(FrontierProfiles frontier, FrontierTelework telework, FrontierLabels labels, ITabularPdfRenderer pdf)
{
    /// <summary>Builds the attendance attestation.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The attestation.</returns>
    public Task<FrontierAttestationDto> AttestationAsync(Employee employee, int year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        return AttestationCoreAsync(employee, year, cancellationToken);
    }

    /// <summary>Renders the attendance attestation as a PDF in the language of the request.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public Task<LedgerExportFile> AttestationPdfAsync(Employee employee, int year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        return AttestationPdfCoreAsync(employee, year, cancellationToken);
    }

    private static double Days(IEnumerable<PayrollFrontierWorkLog> rows, params string[] locations) =>
        (double)FrontierDecimals.Round(rows.Where(row => locations.Contains(row.Location, StringComparer.Ordinal)).Sum(row => row.DayFraction));

    private static string Number(double value) => FrontierDecimals.Days((decimal)value);

    private async Task<FrontierAttestationDto> AttestationCoreAsync(Employee employee, int year, CancellationToken cancellationToken)
    {
        var rules = frontier.RulesOf(year);
        var profile = await frontier.FindAsync(employee.Id, cancellationToken).ConfigureAwait(false) ?? FrontierProfiles.NewProfile(employee.Id);
        var rows = await telework.YearLogsAsync(employee.Id, year, cancellationToken).ConfigureAwait(false);
        var nights = await frontier.NightsOfAsync(employee.Id, year, cancellationToken).ConfigureAwait(false);
        var swiss = Days(rows, PayrollFrontierWorkLocations.SwissOffice, PayrollFrontierWorkLocations.BusinessTravelCh);
        var returnsDaily = profile.FrontierReturnsDaily;
        return new FrontierAttestationDto
        {
            Year = year,
            DaysInSwitzerland = swiss,
            RemoteDaysItaly = Days(rows, PayrollFrontierWorkLocations.ItalyRemote),
            BusinessTravelDays = Days(rows, PayrollFrontierWorkLocations.BusinessTravelCh, PayrollFrontierWorkLocations.BusinessTravelOther),
            LeaveDays = Days(rows, PayrollFrontierWorkLocations.LeaveHoliday),
            DailyReturnDays = returnsDaily ? swiss : 0d,
            NightsAway = nights,
            DailyReturnCompliant = returnsDaily && nights <= rules.MaximumNightsAway,
            WeeklyReturn = !returnsDaily,
        };
    }

    private async Task<LedgerExportFile> AttestationPdfCoreAsync(Employee employee, int year, CancellationToken cancellationToken)
    {
        var data = await AttestationCoreAsync(employee, year, cancellationToken).ConfigureAwait(false);
        var yes = await labels.TextAsync("yes", cancellationToken).ConfigureAwait(false);
        var no = await labels.TextAsync("no", cancellationToken).ConfigureAwait(false);
        IReadOnlyList<IReadOnlyList<string>> rows =
        [
            [await labels.TextAsync("att_days_ch", cancellationToken).ConfigureAwait(false), Number(data.DaysInSwitzerland)],
            [await labels.TextAsync("att_remote", cancellationToken).ConfigureAwait(false), Number(data.RemoteDaysItaly)],
            [await labels.TextAsync("att_travel", cancellationToken).ConfigureAwait(false), Number(data.BusinessTravelDays)],
            [await labels.TextAsync("att_leave", cancellationToken).ConfigureAwait(false), Number(data.LeaveDays)],
            [await labels.TextAsync("att_daily_return", cancellationToken).ConfigureAwait(false), Number(data.DailyReturnDays)],
            [await labels.TextAsync("att_nights", cancellationToken).ConfigureAwait(false), data.NightsAway.ToString(CultureInfo.InvariantCulture)],
            [await labels.TextAsync("att_compliant", cancellationToken).ConfigureAwait(false), data.DailyReturnCompliant ? yes : no],
        ];
        var title = await labels.TextAsync("att_title", cancellationToken).ConfigureAwait(false);
        var document = new TabularPdfDocument(
            title + " " + year.ToString(CultureInfo.InvariantCulture),
            employee.FullName,
            await labels.ItemValueHeadersAsync(cancellationToken).ConfigureAwait(false),
            rows,
            []);
        var bytes = await pdf.RenderAsync(document, 1, cancellationToken).ConfigureAwait(false);
        return new LedgerExportFile(bytes, "application/pdf", "Attestazione_presenza_" + year.ToString(CultureInfo.InvariantCulture) + ".pdf");
    }
}
