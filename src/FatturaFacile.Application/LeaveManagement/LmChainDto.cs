// <copyright file="LmChainDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>An approval chain as returned to clients.</summary>
public sealed record LmChainDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the leave type code.</summary>
    public string LeaveType { get; init; } = string.Empty;

    /// <summary>Gets the country.</summary>
    public string? Country { get; init; }

    /// <summary>Gets a value indicating whether the chain applies.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the steps in order.</summary>
    public IReadOnlyList<LmChainStepDto> Steps { get; init; } = [];
}
