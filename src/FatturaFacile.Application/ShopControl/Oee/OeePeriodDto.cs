// <copyright file="OeePeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>The figures of a bucket.</summary>
public sealed record OeePeriodDto : OeeMetricsDto
{
    /// <summary>Gets the start.</summary>
    public DateTimeOffset From { get; init; }

    /// <summary>Gets the end.</summary>
    public DateTimeOffset To { get; init; }
}
