// <copyright file="ActionCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// What an AI result would change, which decides the human review (Laravel "ActionCategory").
/// </summary>
public static class ActionCategories
{
    /// <summary>The result changes nothing.</summary>
    public const string None = "none";

    /// <summary>The result would change accounting data.</summary>
    public const string Accounting = "accounting";

    /// <summary>The result would change tax data.</summary>
    public const string Tax = "tax";

    /// <summary>The result would change HR data.</summary>
    public const string Hr = "hr";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 16;

    /// <summary>Gets every category.</summary>
    public static IReadOnlyList<string> All { get; } = [None, Accounting, Tax, Hr];
}
