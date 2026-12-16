// <copyright file="DriverValueInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>The value of a driver for one center (Laravel "DriverValuesRequest" "values.*").</summary>
/// <param name="AnalyticalCenterId">The center.</param>
/// <param name="Value">The value, from 0 to 99999999999999.</param>
public sealed record DriverValueInput(Guid? AnalyticalCenterId, decimal? Value);
