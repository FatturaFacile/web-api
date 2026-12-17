// <copyright file="RoutingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>A routing.</summary>
public sealed record RoutingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string RoutingNumber { get; init; } = string.Empty;

    /// <summary>Gets the produced item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string? ItemCode { get; init; }

    /// <summary>Gets the item name.</summary>
    public string? ItemName { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the revision.</summary>
    public string Revision { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether this is the default routing of the item.</summary>
    public bool IsDefault { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly? EffectiveFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? EffectiveTo { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the bill of materials.</summary>
    public Guid? BomId { get; init; }

    /// <summary>Gets the number of operations.</summary>
    public int OperationsCount { get; init; }

    /// <summary>Gets the operations, only for a single routing.</summary>
    public IReadOnlyList<RoutingOperationDto>? Operations { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }
}
