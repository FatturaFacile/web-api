// <copyright file="RetainerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Retainer;

/// <summary>The prepaid retainer of a project: its balance and the latest movements.</summary>
public sealed record RetainerDto
{
    /// <summary>Gets the balance.</summary>
    public RetainerBalanceDto Balance { get; init; } = new();

    /// <summary>Gets the latest movements, most recent first.</summary>
    public IReadOnlyList<RetainerEntryDto> Entries { get; init; } = [];
}
