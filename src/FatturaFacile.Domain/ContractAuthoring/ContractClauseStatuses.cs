// <copyright file="ContractClauseStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// The states of a clause of the authoring library.
/// </summary>
public static class ContractClauseStatuses
{
    /// <summary>The value "draft".</summary>
    public const string Draft = "draft";

    /// <summary>The value "approved".</summary>
    public const string Approved = "approved";

    /// <summary>The value "retired".</summary>
    public const string Retired = "retired";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Approved, Retired];
}
