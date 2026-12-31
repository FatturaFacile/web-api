// <copyright file="StatutoryFrontierRulesProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>
/// The statutory frontier rules of a year. The legal parameter tables of the payroll module (`frontier_italy` and
/// `frontier_tax_it`, which override the statutory figures) arrive with the legal tables slice.
/// </summary>
public sealed class StatutoryFrontierRulesProvider : IFrontierRulesProvider
{
    /// <summary>Italian Law 199/2025 lowered the second IRPEF rate from 35 % to 33 % from the tax year 2026.</summary>
    private const int FirstYearOfReducedSecondRate = 2026;

    private static readonly FrontierRules BeforeReducedSecondRate = FrontierRules.Default with
    {
        IrpefBrackets =
        [
            new(Upto: 28000m, Rate: 23m),
            new(Upto: 50000m, Rate: 35m),
            new(Upto: null, Rate: 43m),
        ],
    };

    /// <inheritdoc/>
    public FrontierRules ForYear(int year) => year < FirstYearOfReducedSecondRate ? BeforeReducedSecondRate : FrontierRules.Default;
}
