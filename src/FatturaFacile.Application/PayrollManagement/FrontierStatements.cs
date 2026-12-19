// <copyright file="FrontierStatements.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>
/// The payslip level cross-border breakdown and the annual Art. 165 TUIR statement of the new frontier workers, built from the
/// closed payroll runs and frozen on request with the exchange rate it was calculated with.
/// </summary>
/// <param name="frontier">The frontier profiles.</param>
/// <param name="payslips">The payslips of the closed runs.</param>
/// <param name="statements">The frozen statements.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class FrontierStatements(
    FrontierProfiles frontier,
    FrontierPayslips payslips,
    IRepository<PayrollFrontierTaxStatement> statements,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    private static readonly JsonSerializerOptions FigureOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Calculates the Art. 165 credit from the figures given: nothing is read or saved.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="input">The figures; the regime is ignored, a simulation is always for the new regime.</param>
    /// <returns>The simulation.</returns>
    public FrontierStatementDto Simulate(int year, Art165Input input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var rules = frontier.RulesOf(year);
        var theoretical = FrontierDecimals.Round(input.SwissTaxPaidChf * 100m / rules.SwissSharePercent);
        var figures = input with { Regime = PayrollFrontierRegimes.New, TheoreticalTax100Chf = theoretical };
        return Art165Calculator.Calculate(figures, rules) with { Year = year, ExchangeRateSource = "request" };
    }

    /// <summary>Breaks a payslip down for a frontier worker.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="payslipId">The payslip.</param>
    /// <param name="rate">The CHF/EUR rate of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The breakdown.</returns>
    public Task<FrontierBreakdownDto> BreakdownAsync(Employee employee, Guid payslipId, decimal? rate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        return BreakdownCoreAsync(employee, payslipId, rate, cancellationToken);
    }

    /// <summary>Calculates the Art. 165 statement of a year from the closed runs.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="options">The exchange rate of the request (the average rate of the year when it is missing) and the other income.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    public Task<FrontierStatementDto> StatementAsync(Employee employee, int year, FrontierStatementOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(options);
        return StatementCoreAsync(employee, year, options, cancellationToken);
    }

    /// <summary>Freezes the statement of the year: a second call replaces the first.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="options">The exchange rate of the request (the average rate of the year when it is missing) and the other income.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The frozen statement.</returns>
    public Task<FrontierStatementDto> FreezeAsync(Employee employee, int year, FrontierStatementOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(options);
        return FreezeCoreAsync(employee, year, options, cancellationToken);
    }

    private static decimal Number(string text) => decimal.Parse(text, CultureInfo.InvariantCulture);

    private async Task<FrontierBreakdownDto> BreakdownCoreAsync(Employee employee, Guid payslipId, decimal? rate, CancellationToken cancellationToken)
    {
        var (payslip, lines) = await payslips.FindAsync(employee.Id, payslipId, cancellationToken).ConfigureAwait(false);
        var rules = frontier.RulesOf(payslip.Year);
        var (profile, classification) = await frontier.ClassifyEmployeeAsync(employee.Id, payslip.Year, rules, cancellationToken).ConfigureAwait(false);
        var treatment = new FrontierTaxTreatment(classification.EffectiveRegime, rules.SwissSharePercent, profile.FrontierApply80PercentBasis);
        return CrossBorderPayrollCalculator.FromPayslip(payslip, lines, treatment, rate ?? rules.ChfEurRate);
    }

    private async Task<FrontierStatementDto> StatementCoreAsync(Employee employee, int year, FrontierStatementOptions options, CancellationToken cancellationToken)
    {
        var figures = await CalculateAsync(employee, year, options, cancellationToken).ConfigureAwait(false);
        return await EnvelopeAsync(employee, year, figures, justFrozen: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task<FrontierStatementDto> FreezeCoreAsync(Employee employee, int year, FrontierStatementOptions options, CancellationToken cancellationToken)
    {
        var figures = await CalculateAsync(employee, year, options, cancellationToken).ConfigureAwait(false);
        var employeeId = employee.Id;
        var row = (await statements.ListAsync(s => s.EmployeeId == employeeId && s.Year == year, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var isNew = row is null;
        row ??= new PayrollFrontierTaxStatement { EmployeeId = employeeId, Year = year };
        row.Regime = figures.Regime;
        row.ExchangeRate = Number(figures.ExchangeRate);
        row.GrossEur = Number(figures.Income.GrossEur);
        row.TaxableBaseEur = Number(figures.TaxableBaseEur);
        row.SwissTaxPaidEur = Number(figures.SwissTax.PaidEur);
        row.CreditArt165Eur = Number(figures.CreditArt165Eur);
        row.ResidualIrpefEur = Number(figures.ResidualIrpefEur);
        row.Figures = JsonSerializer.Serialize(figures, FigureOptions);
        row.GeneratedAt = clock.UtcNow;
        row.GeneratedBy = currentUser.UserId;
        if (isNew)
        {
            await statements.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            statements.Update(row);
        }

        return await EnvelopeAsync(employee, year, figures, row, cancellationToken).ConfigureAwait(false);
    }

    private async Task<FrontierStatementDto> CalculateAsync(Employee employee, int year, FrontierStatementOptions options, CancellationToken cancellationToken)
    {
        var rules = frontier.RulesOf(year);
        var (profile, classification) = await frontier.ClassifyEmployeeAsync(employee.Id, year, rules, cancellationToken).ConfigureAwait(false);
        var regime = classification.EffectiveRegime;
        var source = options.ExchangeRate is not null ? "request" : "parameters";
        var rate = options.ExchangeRate ?? rules.ChfEurRate ?? throw PayrollErrors.ExchangeRateMissing();
        var amounts = await payslips.ClosedAmountsOfAsync(employee.Id, year, cancellationToken).ConfigureAwait(false);
        var withheld = amounts.Tax;
        var halved = profile.FrontierApply80PercentBasis && string.Equals(regime, PayrollFrontierRegimes.New, StringComparison.Ordinal) && rules.SwissSharePercent != 0m;
        var input = new Art165Input(regime, amounts.Gross, amounts.SocialContributions, withheld, rate)
        {
            OtherIncomeEur = options.OtherIncomeOrZero,
            TheoreticalTax100Chf = halved ? FrontierDecimals.Round(withheld * 100m / rules.SwissSharePercent) : withheld,
        };
        var statement = Art165Calculator.Calculate(input, rules);
        return statement with
        {
            Year = year,
            ExchangeRateSource = source,
            Warnings = amounts.Payslips == 0 ? [.. statement.Warnings, "no_closed_payslips"] : statement.Warnings,
        };
    }

    private async Task<FrontierStatementDto> EnvelopeAsync(Employee employee, int year, FrontierStatementDto figures, PayrollFrontierTaxStatement? justFrozen, CancellationToken cancellationToken)
    {
        var employeeId = employee.Id;
        var frozen = justFrozen ?? (await statements.ListAsync(s => s.EmployeeId == employeeId && s.Year == year, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return figures with
        {
            EmployeeId = employeeId,
            EmployeeName = employee.FullName,
            Year = year,
            Frozen = frozen is null ? null : new FrontierFrozenDto { Id = frozen.Id, GeneratedAt = frozen.GeneratedAt.ToString("O", CultureInfo.InvariantCulture) },
        };
    }
}
