// <copyright file="GetItalianPayrollF24QueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>
/// Handles <see cref="GetItalianPayrollF24Query"/> from the accounting figures of the month: IRPEF withheld (tax code 1001), the regional and
/// municipal surtaxes (the figures are one amount, so one line "3802/3848"), the INPS contributions (employee and employer, reason DM10) and
/// the INAIL accrual.
/// </summary>
/// <param name="periods">The periods.</param>
/// <param name="imports">The accounting imports.</param>
public sealed class GetItalianPayrollF24QueryHandler(
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<ItalianPayrollAccountingImport> imports)
    : IRequestHandler<GetItalianPayrollF24Query, ItalianPayrollF24SummaryDto>
{
    private const int DueDay = 16;

    /// <inheritdoc/>
    public Task<ItalianPayrollF24SummaryDto> Handle(GetItalianPayrollF24Query request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Add(List<ItalianPayrollF24LineDto> lines, string section, string code, string description, string reference, decimal amount)
    {
        if (ItalianPayrollAmounts.Round(amount) != 0m)
        {
            lines.Add(new ItalianPayrollF24LineDto(section, code, description, reference, ItalianPayrollAmounts.Text(amount)));
        }
    }

    private async Task<ItalianPayrollF24SummaryDto> HandleCoreAsync(GetItalianPayrollF24Query request, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(request.PeriodId, cancellationToken).ConfigureAwait(false) ?? throw ItalianPayrollErrors.PeriodNotFound();
        var figures = (await imports.ListAsync(i => i.PayrollPeriodId == period.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw ItalianPayrollErrors.AccountingNotImported();
        var reference = string.Create(CultureInfo.InvariantCulture, $"{period.Month:00}/{period.Year:0000}");
        var lines = new List<ItalianPayrollF24LineDto>();
        Add(lines, "erario", "1001", "IRPEF withheld from employees", reference, figures.IrpefWithholding);
        Add(lines, "erario", "3802/3848", "Regional and municipal surtaxes", reference, figures.RegionalMunicipalAddizionali);
        Add(lines, "inps", "DM10", "INPS contributions of employees and employer", reference, figures.InpsEmployeeWithholding + figures.InpsEmployerContribution);
        Add(lines, "inail", "INAIL", "INAIL accrual", reference, figures.InailAccrual);
        var total = ItalianPayrollAmounts.Round(figures.IrpefWithholding) + ItalianPayrollAmounts.Round(figures.RegionalMunicipalAddizionali)
            + ItalianPayrollAmounts.Round(figures.InpsEmployeeWithholding + figures.InpsEmployerContribution) + ItalianPayrollAmounts.Round(figures.InailAccrual);
        var due = new DateOnly(period.Year, period.Month, 1).AddMonths(1).AddDays(DueDay - 1);
        return new ItalianPayrollF24SummaryDto(period.Id, period.Year, period.Month, due.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), lines, ItalianPayrollAmounts.Text(total));
    }
}
