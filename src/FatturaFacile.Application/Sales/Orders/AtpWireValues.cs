// <copyright file="AtpWireValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// The wire values and limits of the ATP/CTP check (Laravel "AtpCtpCalculationService" and "AtpCheckRequest"). Only the
/// outcome of a product without inventory tracking is produced until the inventory slice is ported.
/// </summary>
public static class AtpWireValues
{
    /// <summary>
    /// The promise status of a line that can be delivered on time.
    /// </summary>
    public const string AvailableOnTime = "available_on_time";

    /// <summary>
    /// The suggestion of a line that can be delivered in full right away.
    /// </summary>
    public const string FullImmediate = "full_immediate";

    /// <summary>
    /// The maximum number of lines of a check request.
    /// </summary>
    public const int MaxLines = 200;

    /// <summary>
    /// The number of decimals of a quantity.
    /// </summary>
    public const int QuantityDecimals = 4;
}
