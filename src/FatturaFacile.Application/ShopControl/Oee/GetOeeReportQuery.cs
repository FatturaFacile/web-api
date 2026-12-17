// <copyright file="GetOeeReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>The effectiveness of a work center or machine.</summary>
public sealed record GetOeeReportQuery : IQuery<OeeReportDto>
{
    /// <summary>Gets the work center.</summary>
    public string? WorkCenterId { get; init; }

    /// <summary>Gets the machine.</summary>
    public string? MachineCenterId { get; init; }

    /// <summary>Gets the start of the period.</summary>
    public string? From { get; init; }

    /// <summary>Gets the end of the period.</summary>
    public string? To { get; init; }

    /// <summary>Gets the granularity.</summary>
    public string? Granularity { get; init; }

    /// <summary>Gets a value indicating whether the figures by bucket are wanted.</summary>
    public bool WithSeries { get; init; }
}
