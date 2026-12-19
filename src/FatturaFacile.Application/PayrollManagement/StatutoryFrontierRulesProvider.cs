// <copyright file="StatutoryFrontierRulesProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>
/// The statutory frontier rules for every year. The legal parameter tables of the payroll module (`frontier_italy` and
/// `frontier_tax_it`, which override the statutory figures) arrive with the legal tables slice.
/// </summary>
public sealed class StatutoryFrontierRulesProvider : IFrontierRulesProvider
{
    /// <inheritdoc/>
    public FrontierRules ForYear(int year) => FrontierRules.Default;
}
