// <copyright file="IShelfLifeRuleFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The fields of a shelf-life rule that a client can send (the legacy "StoreCustomerShelfLifeRuleRequest"), shared by the creation and
/// the change.
/// </summary>
public interface IShelfLifeRuleFields
{
    /// <summary>
    /// Gets the "customer_id" field.
    /// </summary>
    public Optional<Guid?> CustomerId { get; }

    /// <summary>
    /// Gets the "sales_channel" field.
    /// </summary>
    public Optional<string?> SalesChannel { get; }

    /// <summary>
    /// Gets the "stock_item_id" field.
    /// </summary>
    public Optional<Guid?> StockItemId { get; }

    /// <summary>
    /// Gets the "stock_item_category_id" field.
    /// </summary>
    public Optional<Guid?> StockItemCategoryId { get; }

    /// <summary>
    /// Gets the "min_residual_days" field.
    /// </summary>
    public Optional<int?> MinResidualDays { get; }

    /// <summary>
    /// Gets the "min_residual_percent" field.
    /// </summary>
    public Optional<decimal?> MinResidualPercent { get; }

    /// <summary>
    /// Gets the "enforcement_mode" field.
    /// </summary>
    public Optional<string?> EnforcementMode { get; }

    /// <summary>
    /// Gets the "reference_date_type" field.
    /// </summary>
    public Optional<string?> ReferenceDateType { get; }

    /// <summary>
    /// Gets the "priority" field.
    /// </summary>
    public Optional<int?> Priority { get; }

    /// <summary>
    /// Gets the "is_active" field.
    /// </summary>
    public Optional<bool?> IsActive { get; }

    /// <summary>
    /// Gets the "notes" field.
    /// </summary>
    public Optional<string?> Notes { get; }
}
