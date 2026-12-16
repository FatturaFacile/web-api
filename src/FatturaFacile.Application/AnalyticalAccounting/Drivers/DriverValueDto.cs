// <copyright file="DriverValueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>The value of an allocation driver for a center and a month (Laravel "DriverValueResource").</summary>
public sealed record DriverValueDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the driver.</summary>
    public Guid AllocationDriverId { get; init; }

    /// <summary>Gets the center.</summary>
    public Guid AnalyticalCenterId { get; init; }

    /// <summary>Gets the month, as "yyyy-MM".</summary>
    public string PeriodKey { get; init; } = string.Empty;

    /// <summary>Gets the value.</summary>
    public decimal Value { get; init; }
}
