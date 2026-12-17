// <copyright file="GetSpcChartQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Analytics;

/// <summary>The control chart of a quantitative parameter; the values are the raw query strings.</summary>
public sealed record GetSpcChartQuery : IRequest<SpcChartDto>
{
    /// <summary>Gets the parameter.</summary>
    public string? ParameterId { get; init; }

    /// <summary>Gets the product.</summary>
    public string? ProductId { get; init; }

    /// <summary>Gets the first day.</summary>
    public string? From { get; init; }

    /// <summary>Gets the last day.</summary>
    public string? To { get; init; }

    /// <summary>Gets the number of latest inspections, 100 when not sent.</summary>
    public string? Limit { get; init; }
}
