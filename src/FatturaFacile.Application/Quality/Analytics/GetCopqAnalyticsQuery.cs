// <copyright file="GetCopqAnalyticsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Analytics;

/// <summary>The cost of poor quality; the values are the raw query strings.</summary>
public sealed record GetCopqAnalyticsQuery : IRequest<CopqAnalyticsDto>
{
    /// <summary>Gets the first day.</summary>
    public string? From { get; init; }

    /// <summary>Gets the last day.</summary>
    public string? To { get; init; }

    /// <summary>Gets the product.</summary>
    public string? ProductId { get; init; }

    /// <summary>Gets the supplier.</summary>
    public string? SupplierId { get; init; }
}
