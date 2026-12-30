// <copyright file="IntercompanyMatrixDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The quadrature matrix of a group at a date.
/// </summary>
public sealed record IntercompanyMatrixDto
{
    /// <summary>Gets the group currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the date.</summary>
    public DateOnly AsOfDate { get; init; }

    /// <summary>Gets the entities.</summary>
    public IReadOnlyList<IntercompanyMatrixEntityDto> Entities { get; init; } = [];

    /// <summary>Gets the pairs.</summary>
    public IReadOnlyList<IntercompanyMatrixCellDto> Cells { get; init; } = [];
}
