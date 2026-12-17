// <copyright file="AffectedBomDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>An affected bill of materials.</summary>
public sealed record AffectedBomDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the bill.</summary>
    public Guid BomId { get; init; }

    /// <summary>Gets the number.</summary>
    public string? BomNumber { get; init; }

    /// <summary>Gets the name.</summary>
    public string? BomName { get; init; }

    /// <summary>Gets the revision.</summary>
    public string? BomRevision { get; init; }

    /// <summary>Gets the status.</summary>
    public string? BomStatus { get; init; }

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }
}
