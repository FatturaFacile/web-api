// <copyright file="SkuAccuracyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The accuracy of a product.</summary>
public sealed record SkuAccuracyDto : AccuracyMetrics
{
    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the product code.</summary>
    public string? Sku { get; init; }

    /// <summary>Gets the product name.</summary>
    public string? Name { get; init; }
}
