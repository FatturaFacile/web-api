// <copyright file="MesIntervalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>A time interval of a phase.</summary>
public sealed record MesIntervalDto
{
    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the operator.</summary>
    public Guid? OperatorId { get; init; }

    /// <summary>Gets a value indicating whether it is attended.</summary>
    public bool MachineAttended { get; init; }

    /// <summary>Gets the suspension reason.</summary>
    public string? SuspensionReason { get; init; }

    /// <summary>Gets the start.</summary>
    public DateTime StartedAt { get; init; }

    /// <summary>Gets the end.</summary>
    public DateTime? EndedAt { get; init; }
}
