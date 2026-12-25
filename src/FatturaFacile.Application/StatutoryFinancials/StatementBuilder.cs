// <copyright file="StatementBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Builds the balance sheet and the income statement of a year from the ledger.</summary>
/// <param name="ledger">The ledger.</param>
/// <param name="years">The fiscal years.</param>
public sealed class StatementBuilder(StatutoryLedgerReader ledger, IRepository<FiscalYear> years)
{
    /// <summary>Builds the statements.</summary>
    /// <param name="request">The standard, method, years and rounding.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statements.</returns>
    public Task<StatementBundle> BuildAsync(StatementRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return BuildCoreAsync(request, cancellationToken);
    }

    private static List<ReclassificationWarningDto> Warnings(ClassificationResult classification, QuadratureResult quadrature, bool noComparative)
    {
        var warnings = classification.Unmapped
            .Select(u => new ReclassificationWarningDto
            {
                Code = "validation.unmapped_account",
                Severity = "warning",
                Params = new Dictionary<string, string>(StringComparer.Ordinal) { ["account"] = u.AccountCode, ["line"] = u.Line ?? string.Empty },
            })
            .ToList();
        foreach (var (statement, residual) in (ReadOnlySpan<(string, decimal)>)[("balance_sheet", quadrature.BalanceSheetResidual), ("income_statement", quadrature.IncomeStatementResidual)])
        {
            if (residual != 0m)
            {
                warnings.Add(new ReclassificationWarningDto
                {
                    Code = "validation.rounding_residual",
                    Params = new Dictionary<string, string>(StringComparer.Ordinal) { ["statement"] = statement, ["residual"] = SfMoney.Text(residual) },
                });
            }
        }

        if (noComparative)
        {
            warnings.Add(new ReclassificationWarningDto { Code = "validation.comparative_missing" });
        }

        return warnings;
    }

    private async Task<StatementBundle> BuildCoreAsync(StatementRequest request, CancellationToken cancellationToken)
    {
        var strategy = StatutoryStandards.For(request.Standard);
        var method = strategy.IncomeStatementMethods(request.Standard).Contains(request.Method, StringComparer.Ordinal)
            ? request.Method
            : StatutoryVocabulary.TotalCost;
        var effective = request with { Method = method };
        var scheme = StatutoryStandards.Scheme(request.Standard);
        var balanceSheet = new LineCatalog(StatutoryReferenceData.Definitions(strategy.Jurisdiction, "balance_sheet").Values, scheme);
        var incomeStatement = new LineCatalog(StatutoryReferenceData.Definitions(strategy.Jurisdiction, "income_statement", method).Values, scheme);
        var codes = strategy.RoundingCodes(method);

        var current = await YearAsync(effective, codes, incomeStatement, request.Year.StartDate, request.Year.EndDate, cancellationToken).ConfigureAwait(false);
        var quadrature = RoundingQuadrature.Apply(balanceSheet, incomeStatement, current.Balance, current.Income, codes, request.Scale);
        QuadratureResult? comparative = null;
        if (request.ComparativeYear is { } prior)
        {
            var amounts = await YearAsync(effective, codes, incomeStatement, prior.StartDate, prior.EndDate, cancellationToken).ConfigureAwait(false);
            comparative = RoundingQuadrature.Apply(balanceSheet, incomeStatement, amounts.Balance, amounts.Income, codes, request.Scale);
        }

        var opening = await OpeningAsync(effective, codes, incomeStatement, cancellationToken).ConfigureAwait(false);
        return new StatementBundle
        {
            Standard = request.Standard,
            Method = method,
            Scale = request.Scale,
            BalanceSheet = balanceSheet,
            IncomeStatement = incomeStatement,
            BalanceSheetExact = current.Balance,
            IncomeStatementExact = current.Income,
            Quadrature = quadrature,
            ComparativeBalanceSheet = comparative?.BalanceSheetTotals,
            ComparativeIncomeStatement = comparative?.IncomeStatementTotals,
            OpeningBalanceSheet = opening.Balance,
            OpeningProfit = opening.Balance.Of(codes.BsProfit),
            Codes = codes,
            Report = new ReclassificationReport
            {
                IncomeLeaves = current.Classification.IncomeLeaves.ToDictionary(StringComparer.Ordinal),
                Bifront = [.. current.Classification.Bifront],
                Unmapped = [.. current.Classification.Unmapped],
                Sources = current.Classification.Sources,
                Warnings = Warnings(current.Classification, quadrature, request.ComparativeYear is null),
            },
        };
    }

    private async Task<YearAmounts> OpeningAsync(StatementRequest request, RoundingCodes codes, LineCatalog incomeStatement, CancellationToken cancellationToken)
    {
        var openingDate = request.Year.StartDate.AddDays(-1);
        var yearId = request.Year.Id;
        var companyId = request.Year.CompanyId;
        var prior = request.ComparativeYear
            ?? (await years.ListAsync(y => y.EndDate == openingDate && y.Id != yearId && y.CompanyId == companyId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var priorStart = prior?.StartDate ?? request.Year.StartDate.AddYears(-1);
        return await YearAsync(request, codes, incomeStatement, priorStart, openingDate, cancellationToken).ConfigureAwait(false);
    }

    private async Task<YearAmounts> YearAsync(
        StatementRequest request,
        RoundingCodes codes,
        LineCatalog incomeStatement,
        DateOnly first,
        DateOnly last,
        CancellationToken cancellationToken)
    {
        var balances = await ledger.CumulativeAsync(first, last, request.Year.CompanyId, cancellationToken).ConfigureAwait(false);
        var movements = await ledger.MovementsAsync(first, last, request.Year.CompanyId, cancellationToken).ConfigureAwait(false);
        var classification = AccountClassifier.Classify(request.Standard, balances.Concat(movements));
        var income = classification.IncomeLeaves.ToDictionary(StringComparer.Ordinal);
        if (string.Equals(request.Method, StatutoryVocabulary.CostOfSales, StringComparison.Ordinal))
        {
            income = CogsAllocation.Convert(income, request.CogsShares).ToDictionary(StringComparer.Ordinal);
        }

        var balance = classification.BalanceLeaves.ToDictionary(StringComparer.Ordinal);
        balance[codes.BsProfit] = incomeStatement.Totals(income).Of(codes.IsProfit);
        return new YearAmounts(classification, balance, income);
    }
}
