// <copyright file="InflationIndexDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The value of an inflation index for a month.
/// </summary>
/// <param name="Id">The record.</param>
/// <param name="IndexType">The index.</param>
/// <param name="ReferenceMonth">The month, as "yyyy-MM".</param>
/// <param name="IndexValue">The value.</param>
/// <param name="BasePeriod">The base period.</param>
/// <param name="Source">The source.</param>
public sealed record InflationIndexDto(Guid Id, string IndexType, string ReferenceMonth, decimal IndexValue, string? BasePeriod, string? Source)
{
    /// <summary>Presents an index value.</summary>
    /// <param name="index">The index value.</param>
    /// <returns>The DTO.</returns>
    public static InflationIndexDto From(InflationIndex index)
    {
        ArgumentNullException.ThrowIfNull(index);
        return new InflationIndexDto(index.Id, index.IndexType, index.ReferenceMonth.ToString("yyyy-MM", System.Globalization.CultureInfo.InvariantCulture), index.IndexValue, index.BasePeriod, index.Source);
    }
}
