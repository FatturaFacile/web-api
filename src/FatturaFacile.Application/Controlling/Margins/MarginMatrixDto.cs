// <copyright file="MarginMatrixDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>A two-dimensional cross-tab of the margins.</summary>
public sealed record MarginMatrixDto
{
    /// <summary>Gets the row dimension.</summary>
    public string RowDimension { get; init; } = string.Empty;

    /// <summary>Gets the column dimension.</summary>
    public string ColDimension { get; init; } = string.Empty;

    /// <summary>Gets the measure of the cells.</summary>
    public string Measure { get; init; } = string.Empty;

    /// <summary>Gets the margin tier.</summary>
    public string MarginTier { get; init; } = string.Empty;

    /// <summary>Gets the rows.</summary>
    public IReadOnlyList<MarginKeyDto> Rows { get; init; } = [];

    /// <summary>Gets the columns.</summary>
    public IReadOnlyList<MarginKeyDto> Columns { get; init; } = [];

    /// <summary>Gets the cells that hold facts.</summary>
    public IReadOnlyList<MarginCellDto> Cells { get; init; } = [];
}
