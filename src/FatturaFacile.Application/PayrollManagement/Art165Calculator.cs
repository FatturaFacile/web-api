// <copyright file="Art165Calculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>
/// Italian side of the new regime: IRPEF on the cross-border income after the statutory franchigia and the deductible Swiss
/// social contributions, and the foreign tax credit of art. 165 TUIR for the Swiss tax paid. Law 83/2023 lifts the proportional
/// reduction of par. 10, so the credit is limited only by the IRPEF due on the income. The figures in CHF are converted with the
/// average rate of the year.
/// </summary>
public static class Art165Calculator
{
    /// <summary>Calculates the statement.</summary>
    /// <param name="input">The figures.</param>
    /// <param name="rules">The rules of the year.</param>
    /// <returns>The statement, without the employee fields.</returns>
    public static FrontierStatementDto Calculate(Art165Input input, FrontierRules rules)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(rules);
        var rate = input.Rate;
        var grossEur = FrontierDecimals.Round(input.GrossChf * rate);
        var socialEur = FrontierDecimals.Round(input.SocialChf * rate);
        var paidEur = FrontierDecimals.Round(input.SwissTaxPaidChf * rate);
        var applicable = string.Equals(input.Regime, PayrollFrontierRegimes.New, StringComparison.Ordinal);
        var taxable = applicable ? FrontierDecimals.Max(0m, grossEur - socialEur - rules.FranchigiaEur) : 0m;
        var baseEur = taxable + input.OtherIncomeEur;
        var rows = Scale(baseEur, rules.IrpefBrackets);
        var irpef = FrontierDecimals.Max(0m, FrontierDecimals.Round(rows.Sum(row => row.Amount)) - input.ItalianTaxCreditsEur);
        var attributable = baseEur > 0m ? FrontierDecimals.Round(irpef * taxable / baseEur) : 0m;
        var credit = applicable ? Math.Min(paidEur, attributable) : 0m;
        var residual = FrontierDecimals.Max(0m, irpef - credit);
        var excess = applicable ? paidEur - credit : 0m;
        return new FrontierStatementDto
        {
            Regime = input.Regime,
            Applicable = applicable,
            ExchangeRate = FrontierDecimals.Rate(rate),
            Income = new FrontierIncomeDto
            {
                GrossChf = FrontierDecimals.Money(input.GrossChf),
                GrossEur = FrontierDecimals.Money(grossEur),
                SocialChf = FrontierDecimals.Money(input.SocialChf),
                SocialEur = FrontierDecimals.Money(socialEur),
            },
            FranchigiaEur = applicable ? FrontierDecimals.Money(rules.FranchigiaEur) : "0.00",
            TaxableBaseEur = FrontierDecimals.Money(taxable),
            SwissTax = new FrontierSwissTaxDto
            {
                Theoretical100Chf = FrontierDecimals.Money(input.TheoreticalTax100Chf),
                SharePercent = FrontierDecimals.Trimmed(rules.SwissSharePercent),
                PaidChf = FrontierDecimals.Money(input.SwissTaxPaidChf),
                PaidEur = FrontierDecimals.Money(paidEur),
            },
            Irpef = new FrontierIrpefDto
            {
                GrossDueEur = FrontierDecimals.Money(irpef),
                AttributableEur = FrontierDecimals.Money(attributable),
                Brackets = [.. rows.Select(row => row.Dto)],
            },
            CreditArt165Eur = FrontierDecimals.Money(credit),
            ResidualIrpefEur = FrontierDecimals.Money(residual),
            ExcessCreditEur = FrontierDecimals.Money(excess),
            Warnings = applicable ? [] : ["regime_not_applicable"],
        };
    }

    private static List<(decimal Amount, FrontierBracketDto Dto)> Scale(decimal baseEur, IReadOnlyList<FrontierIrpefBracket> bands)
    {
        List<(decimal Amount, FrontierBracketDto Dto)> rows = [];
        var from = 0m;
        foreach (var bracket in bands)
        {
            var top = bracket.Upto is { } upto ? Math.Min(baseEur, upto) : baseEur;
            var slice = FrontierDecimals.Max(0m, top - from);
            var amount = FrontierDecimals.Round(slice * bracket.Rate / 100m);
            rows.Add((amount, new FrontierBracketDto
            {
                From = FrontierDecimals.Money(from),
                To = bracket.Upto is { } limit ? FrontierDecimals.Money(limit) : null,
                RatePercent = FrontierDecimals.Trimmed(bracket.Rate),
                AmountEur = FrontierDecimals.Money(amount),
            }));
            if (bracket.Upto is not { } next)
            {
                break;
            }

            from = next;
        }

        return rows;
    }
}
