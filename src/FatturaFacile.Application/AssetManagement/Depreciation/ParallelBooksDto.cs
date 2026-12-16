// <copyright file="ParallelBooksDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>The two books of the parallel comparison.</summary>
public sealed record ParallelBooksDto
{
    /// <summary>Gets the statutory (civil) book.</summary>
    public ParallelBookDto Statutory { get; init; } = new();

    /// <summary>Gets the tax (fiscal) book.</summary>
    public ParallelBookDto Tax { get; init; } = new();
}
