// <copyright file="F24PrefillService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

using FatturaFacile.Application.Payroll.Italian;
using FatturaFacile.Application.Treasury.Scadenzario;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>
/// Proposes the lines of the F24 paid in a month (Laravel "F24PrefillService"): the VAT settlement of the period that ended the month before,
/// the withholding taxes and the payroll of the month before. Institution codes the sources cannot know are left to the user.
/// </summary>
/// <param name="vatSettlements">The VAT settlements.</param>
/// <param name="withholdings">The withholding settlements.</param>
/// <param name="withholdingLines">The withholding lines.</param>
/// <param name="unitOfWork">The unit of work of the payroll store; a host without one (the Web API) proposes no payroll lines.</param>
/// <param name="payrollEmployees">The payroll employees of the same store.</param>
public sealed class F24PrefillService(
    IRepository<VatSettlement> vatSettlements,
    IRepository<WithholdingSettlement> withholdings,
    IRepository<WithholdingSettlementLine> withholdingLines,
    Application.Common.Interfaces.IUnitOfWork? unitOfWork = null,
    Application.Payroll.Employees.IPayrollEmployeeStore? payrollEmployees = null)
{
    /// <summary>Proposes the lines of a month.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month the F24 is paid in.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposal.</returns>
    public async Task<F24PrefillDto> ForMonthAsync(int year, int month, CancellationToken cancellationToken)
    {
        var reference = new DateOnly(year, month, 1).AddMonths(-1);
        var lines = new List<F24DraftLineDto>();
        lines.AddRange(await VatAsync(reference, cancellationToken).ConfigureAwait(false));
        lines.AddRange(await WithholdingAsync(reference, cancellationToken).ConfigureAwait(false));
        lines.AddRange(await PayrollAsync(reference, cancellationToken).ConfigureAwait(false));
        return new F24PrefillDto(year, month, F24DeadlineCalendar.NextWorkingDay(new DateOnly(year, month, 16)), lines, lines.Sum(l => l.DebitAmount));
    }

    private static F24DraftLineDto Line(string section, string code, decimal debit, string description, string sourceType) =>
        new(section, code, InstitutionCode: null, ReferenceNumber: null, Installment: null, ReferencePeriod: null, ReferencePeriodTo: null, ReferenceYear: null, debit, 0m, F24LineKinds.Tax, sourceType, SourceId: null, description);

    private static string Installment(int period) => "00" + period.ToString("00", CultureInfo.InvariantCulture);

    private static string YearText(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static bool IsDue(VatSettlement settlement) =>
        !string.Equals(settlement.Status, VatSettlementStatuses.Paid, StringComparison.Ordinal) && !settlement.BelowMinimumPayment && settlement.PayableAmount > 0m;

    private static string VatCode(VatSettlement settlement) => settlement.PeriodType switch
    {
        VatPeriodicities.Monthly => "60" + settlement.Period.ToString("00", CultureInfo.InvariantCulture),
        VatPeriodicities.Quarterly => "603" + settlement.Period.ToString(CultureInfo.InvariantCulture),
        _ => "6099",
    };

    private async Task<IEnumerable<F24DraftLineDto>> VatAsync(DateOnly reference, CancellationToken cancellationToken)
    {
        var from = reference;
        var to = reference.AddMonths(1).AddDays(-1);
        var ended = await vatSettlements.ListAsync(s => s.Country == "IT" && s.PeriodTo >= from && s.PeriodTo <= to, cancellationToken).ConfigureAwait(false);
        var rows = ended.Where(IsDue);
        return rows.Select(s => Line(F24Sections.Erario, VatCode(s), s.PayableAmount, F24LineSources.VatSettlement, F24LineSources.VatSettlement) with
        {
            Installment = Installment(s.Period),
            ReferenceYear = YearText(s.Year),
            SourceId = s.Id,
        });
    }

    private async Task<IEnumerable<F24DraftLineDto>> WithholdingAsync(DateOnly reference, CancellationToken cancellationToken)
    {
        var settlement = (await withholdings.ListAsync(
            s => s.Year == reference.Year && s.Month == reference.Month && s.Status == WithholdingSettlementStatuses.Calculated,
            cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (settlement is null)
        {
            return [];
        }

        var id = settlement.Id;
        var rows = await withholdingLines.ListAsync(l => l.WithholdingSettlementId == id && l.F24Code != null, cancellationToken).ConfigureAwait(false);
        return rows
            .GroupBy(l => l.F24Code!, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => Line(F24Sections.Erario, g.Key, g.Sum(l => l.WithheldAmount), F24LineSources.WithholdingSettlement, F24LineSources.WithholdingSettlement) with
            {
                Installment = Installment(reference.Month),
                ReferenceYear = YearText(reference.Year),
                SourceId = id,
            });
    }

    private async Task<IEnumerable<F24DraftLineDto>> PayrollAsync(DateOnly reference, CancellationToken cancellationToken)
    {
        if (unitOfWork is null || payrollEmployees is null)
        {
            return [];
        }

        ItalianPayrollPeriodData data;
        try
        {
            data = await ItalianPayrollPeriodData.LoadAsync(unitOfWork, payrollEmployees, reference.Year, reference.Month, cancellationToken).ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            return [];
        }

        var installment = Installment(reference.Month);
        var current = YearText(reference.Year);
        var previous = YearText(reference.Year - 1);
        var period = reference.ToString("MMyyyy", CultureInfo.InvariantCulture);
        F24DraftLineDto[] lines =
        [
            Payroll(F24Sections.Erario, "1001", data.Deducted(ItalianWageCodes.Irpef), "payroll_irpef") with { Installment = installment, ReferenceYear = current },
            Payroll(F24Sections.Regioni, "3802", data.Deducted(ItalianWageCodes.RegionalSurcharge), "payroll_regional_surtax") with { Installment = installment, ReferenceYear = previous },
            Payroll(F24Sections.Imu, "3848", data.Deducted(ItalianWageCodes.MunicipalSurcharge), "payroll_municipal_surtax") with { Installment = installment, ReferenceYear = previous },
            Payroll(F24Sections.Inps, "DM10", data.Deducted(ItalianWageCodes.InpsEmployee) + data.Added(ItalianWageCodes.InpsEmployer), "payroll_inps") with
            {
                InstitutionCode = data.Settings?.InpsOfficeCode,
                ReferenceNumber = data.Settings?.InpsCompanyNumber,
                ReferencePeriod = period,
                ReferencePeriodTo = period,
            },
        ];
        return lines.Where(l => l.DebitAmount > 0m);

        static F24DraftLineDto Payroll(string section, string code, decimal amount, string description) =>
            Line(section, code, Math.Round(amount, 2, MidpointRounding.AwayFromZero), description, F24LineSources.PayrollPeriod);
    }
}
