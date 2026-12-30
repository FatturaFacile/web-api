// <copyright file="AbacVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// The attributes, operators and effects an attribute-based rule may use.
/// </summary>
public static class AbacVocabulary
{
    /// <summary>The effect that grants a permission only when the conditions match.</summary>
    public const string Allow = "allow";

    /// <summary>The effect that refuses a permission when the conditions match.</summary>
    public const string Deny = "deny";

    /// <summary>Gets the allowed attributes.</summary>
    public static IReadOnlyList<string> Attributes { get; } =
        ["contact.owner_id", "contact.region", "document.total", "company_id", "context.ip", "context.hour", "context.weekday"];

    /// <summary>Gets the allowed operators.</summary>
    public static IReadOnlyList<string> Operators { get; } = ["==", "!=", "<", "<=", ">", ">=", "in", "not_in"];
}
