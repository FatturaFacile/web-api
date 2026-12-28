// <copyright file="StatementStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Writes the statements on a dossier and reads them back.</summary>
public static class StatementStore
{
    /// <summary>Stores the balance sheet, the income statement, the quadrature and the reclassification.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="bundle">The statements.</param>
    public static void Write(StatutoryDossier dossier, StatementBundle bundle)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        ArgumentNullException.ThrowIfNull(bundle);
        var rounded = bundle.Quadrature;
        var codes = bundle.Codes;
        dossier.BalanceSheetJson = StatutoryJson.Write(new BalanceSheetStatementDto
        {
            Lines = StatementLines.Build(bundle.BalanceSheet, rounded.BalanceSheetTotals, bundle.BalanceSheet.Totals(bundle.BalanceSheetExact), bundle.ComparativeBalanceSheet),
            TotalAssets = SfMoney.Text(rounded.BalanceSheetTotals.Of(codes.BsAssets)),
            TotalLiabilitiesEquity = SfMoney.Text(rounded.BalanceSheetTotals.Of(codes.BsLiabilities)),
        });
        dossier.IncomeStatementJson = StatutoryJson.Write(new IncomeStatementStatementDto
        {
            Method = bundle.Method,
            Lines = StatementLines.Build(bundle.IncomeStatement, rounded.IncomeStatementTotals, bundle.IncomeStatement.Totals(bundle.IncomeStatementExact), bundle.ComparativeIncomeStatement),
            NetResult = SfMoney.Text(rounded.IncomeStatementTotals.Of(codes.IsProfit)),
        });
        dossier.NetResult = rounded.IncomeStatementTotals.Of(codes.IsProfit);
        dossier.QuadratureJson = StatutoryJson.Write(new StoredQuadrature
        {
            Scale = bundle.Scale,
            Codes = codes,
            BalanceSheetExact = bundle.BalanceSheetExact,
            IncomeStatementExact = bundle.IncomeStatementExact,
            OpeningBalanceSheetExact = bundle.OpeningBalanceSheet,
            OpeningProfit = bundle.OpeningProfit,
            IncomeStatementResidual = rounded.IncomeStatementResidual,
            BalanceSheetResidual = rounded.BalanceSheetResidual,
            RoundingReserve = rounded.BalanceSheetLeaves.Of(codes.BsReserve),
            RoundingIncome = rounded.IncomeStatementLeaves.Of(codes.IsRoundIncome),
            RoundingCost = rounded.IncomeStatementLeaves.Of(codes.IsRoundCost),
        });
        dossier.ReclassificationJson = StatutoryJson.Write(bundle.Report);
    }

    /// <summary>Removes the generated statements, for a dossier whose standard changed.</summary>
    /// <param name="dossier">The dossier.</param>
    public static void Clear(StatutoryDossier dossier)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        dossier.BalanceSheetJson = null;
        dossier.IncomeStatementJson = null;
        dossier.CashFlowJson = null;
        dossier.QuadratureJson = null;
        dossier.ReclassificationJson = null;
        dossier.EligibilityJson = null;
        dossier.ProfitAllocationJson = null;
        dossier.HiddenReservesResultJson = null;
        dossier.NetResult = null;
        dossier.GeneratedAt = null;
    }

    /// <summary>Reads the statements of a dossier back.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <returns>The statements.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">When the statements were not generated.</exception>
    public static StatementBundle Read(StatutoryDossier dossier)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        var balance = StatutoryJson.Read<BalanceSheetStatementDto>(dossier.BalanceSheetJson) ?? throw StatutoryErrors.StatementsNotGenerated();
        var income = StatutoryJson.Read<IncomeStatementStatementDto>(dossier.IncomeStatementJson) ?? throw StatutoryErrors.StatementsNotGenerated();
        var stored = StatutoryJson.Read<StoredQuadrature>(dossier.QuadratureJson) ?? throw StatutoryErrors.StatementsNotGenerated();
        var family = StatutoryStandards.For(dossier.AccountingStandard).Jurisdiction;
        var scheme = StatutoryStandards.Scheme(dossier.AccountingStandard);
        var balanceSheet = new LineCatalog(StatutoryReferenceData.Definitions(family, "balance_sheet").Values, scheme);
        var incomeStatement = new LineCatalog(StatutoryReferenceData.Definitions(family, "income_statement", income.Method).Values, scheme);
        var balanceTotals = Amounts(balance.Lines);
        var incomeTotals = Amounts(income.Lines);
        return new StatementBundle
        {
            Standard = dossier.AccountingStandard,
            Method = income.Method,
            Scale = stored.Scale,
            BalanceSheet = balanceSheet,
            IncomeStatement = incomeStatement,
            BalanceSheetExact = stored.BalanceSheetExact,
            IncomeStatementExact = stored.IncomeStatementExact,
            Quadrature = new QuadratureResult(
                balanceSheet.Leaves.ToDictionary(l => l.Code, l => balanceTotals.Of(l.Code), StringComparer.Ordinal),
                incomeStatement.Leaves.ToDictionary(l => l.Code, l => incomeTotals.Of(l.Code), StringComparer.Ordinal),
                balanceTotals,
                incomeTotals,
                stored.IncomeStatementResidual,
                stored.BalanceSheetResidual),
            OpeningBalanceSheet = stored.OpeningBalanceSheetExact,
            OpeningProfit = stored.OpeningProfit,
            Codes = stored.Codes,
            Report = StatutoryJson.Read<ReclassificationReport>(dossier.ReclassificationJson) ?? new ReclassificationReport(),
        };
    }

    private static Dictionary<string, decimal> Amounts(IReadOnlyList<StatutoryLineDto> lines) =>
        lines.ToDictionary(l => l.Code, l => SfMoney.Parse(l.Amount), StringComparer.Ordinal);
}
