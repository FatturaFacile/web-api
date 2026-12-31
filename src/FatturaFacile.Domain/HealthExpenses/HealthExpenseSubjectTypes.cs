// <copyright file="HealthExpenseSubjectTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HealthExpenses;

/// <summary>The kinds of subject that report to the Sistema Tessera Sanitaria.</summary>
public static class HealthExpenseSubjectTypes
{
    /// <summary>A professional.</summary>
    public const string Professional = "professional";

    /// <summary>A health structure.</summary>
    public const string Structure = "structure";

    /// <summary>Gets every subject type.</summary>
    public static IReadOnlyList<string> All { get; } = [Professional, Structure];
}
