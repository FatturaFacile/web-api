// <copyright file="AbcSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>The parameters of the activity based costing (Laravel "config/industrial_cost_accounting.php" defaults).</summary>
public static class AbcSettings
{
    /// <summary>The administrative and commercial overhead, in percent of the industrial cost.</summary>
    public const decimal AdminOverheadRatePct = 8m;

    /// <summary>The margin percentage under which a batch can count as eroding.</summary>
    public const decimal LowMarginThresholdPct = 5m;
}
