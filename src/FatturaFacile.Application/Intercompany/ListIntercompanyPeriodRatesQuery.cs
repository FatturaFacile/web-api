// <copyright file="ListIntercompanyPeriodRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Lists the fixed rates in the currency of a group.
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record ListIntercompanyPeriodRatesQuery(Guid GroupId) : IRequest<IReadOnlyList<IntercompanyPeriodRateDto>>
{
    /// <summary>Gets the currency filter.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the rate type filter.</summary>
    public string? RateType { get; init; }

    /// <summary>Gets the period end filter.</summary>
    public DateOnly? PeriodEnd { get; init; }
}
