// <copyright file="FxPoolingTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The pooling techniques of a cash pool (Laravel "PoolingType").</summary>
public static class FxPoolingTypes
{
    /// <summary>The value "physical_zero_balancing".</summary>
    public const string PhysicalZeroBalancing = "physical_zero_balancing";

    /// <summary>The value "target_balancing".</summary>
    public const string TargetBalancing = "target_balancing";

    /// <summary>The value "notional_pooling".</summary>
    public const string NotionalPooling = "notional_pooling";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [PhysicalZeroBalancing, TargetBalancing, NotionalPooling];
}
