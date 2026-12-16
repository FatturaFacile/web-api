// <copyright file="AccountMappingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.AccountMappings;

/// <summary>A posting role with the template of the jurisdiction and the ledger account the company mapped to it.</summary>
public sealed record AccountMappingDto
{
    /// <summary>Gets the posting role.</summary>
    public string Role { get; init; } = string.Empty;

    /// <summary>Gets the line of the statements the role feeds, from the template.</summary>
    public string? StatementReference { get; init; }

    /// <summary>Gets the suggested account code, from the template.</summary>
    public string? SuggestedCode { get; init; }

    /// <summary>Gets the translation key of the role label.</summary>
    public string? LabelKey { get; init; }

    /// <summary>Gets the mapped ledger account.</summary>
    public Guid? AccountId { get; init; }

    /// <summary>Gets the code of the mapped account.</summary>
    public string? AccountCode { get; init; }

    /// <summary>Gets the name of the mapped account.</summary>
    public string? AccountName { get; init; }
}
