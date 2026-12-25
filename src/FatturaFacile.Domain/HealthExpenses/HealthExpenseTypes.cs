// <copyright file="HealthExpenseTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HealthExpenses;

/// <summary>The expense type codes of the Sistema Tessera Sanitaria.</summary>
public static class HealthExpenseTypes
{
    /// <summary>Gets every expense type.</summary>
    public static IReadOnlyList<string> All { get; } = ["TK", "FC", "FV", "SV", "SP", "AD", "AS", "SR", "CT", "PI", "IC", "AA"];
}
