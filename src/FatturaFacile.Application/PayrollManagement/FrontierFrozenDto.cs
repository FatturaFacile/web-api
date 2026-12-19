// <copyright file="FrontierFrozenDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The reference to a frozen Art. 165 statement.</summary>
public sealed record FrontierFrozenDto
{
    /// <summary>Gets the identifier of the frozen statement.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets when the statement was frozen, as ISO 8601.</summary>
    public string GeneratedAt { get; init; } = string.Empty;
}
