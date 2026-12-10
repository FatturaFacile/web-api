// <copyright file="InventoryOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The settings of the inventory module (configuration section "Inventory").
/// </summary>
public sealed class InventoryOptions
{
    /// <summary>
    /// The name of the configuration section.
    /// </summary>
    public const string SectionName = "Inventory";

    /// <summary>
    /// The default approval threshold of a stock adjustment.
    /// </summary>
    public const decimal DefaultAdjustmentApprovalThreshold = 500m;

    /// <summary>
    /// Gets or sets the absolute net value above which a manual stock adjustment waits for a manager (the legacy setting
    /// "INVENTORY_ADJUSTMENT_APPROVAL_THRESHOLD").
    /// </summary>
    public decimal AdjustmentApprovalThreshold { get; set; } = DefaultAdjustmentApprovalThreshold;
}
