// <copyright file="IFrontierRulesProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Resolves the frontier rules of a year.</summary>
public interface IFrontierRulesProvider
{
    /// <summary>Gets the rules of a year.</summary>
    /// <param name="year">The calendar year.</param>
    /// <returns>The rules.</returns>
    public FrontierRules ForYear(int year);
}
