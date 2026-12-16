// <copyright file="DriverFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>The fields shared by the creation and the change of an allocation driver (Laravel "DriverRequest").</summary>
public abstract record DriverFields
{
    /// <summary>Gets the code (up to 40 characters), unique among the drivers of the tenant.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name (up to 160 characters).</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the driver type: AREA_SQM, HEADCOUNT_FTE, MACHINE_HOURS, REVENUE_VOLUME, FIXED_PERCENTAGE or CUSTOM.</summary>
    public Optional<string?> DriverType { get; init; }

    /// <summary>Gets the unit of measure (up to 24 characters).</summary>
    public Optional<string?> Unit { get; init; }

    /// <summary>Gets a value indicating whether the driver can be used.</summary>
    public Optional<bool?> IsActive { get; init; }
}
