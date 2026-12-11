// <copyright file="ShelfLifeRuleApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Applies the fields a client sent to a shelf-life rule: a field that was not sent stays as it is, one sent as null is cleared (the
/// enforcement mode, the reference date, the priority and the active flag keep their value when null).
/// </summary>
public static class ShelfLifeRuleApplier
{
    /// <summary>
    /// Applies the fields to a rule and checks that the result still names a customer or a sales channel and asks for residual days
    /// or a residual percent.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <param name="fields">The fields the client sent.</param>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The rule has no scope or no minimum.</exception>
    public static void Apply(CustomerShelfLifeRule rule, IShelfLifeRuleFields fields)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(fields);
        if (fields.CustomerId.HasValue || fields.SalesChannel.HasValue)
        {
            rule.ApplyTo(
                fields.CustomerId.HasValue ? fields.CustomerId.Value : rule.CustomerId,
                fields.SalesChannel.HasValue ? fields.SalesChannel.Value : rule.SalesChannel);
        }

        if (fields.StockItemId.HasValue || fields.StockItemCategoryId.HasValue)
        {
            rule.Narrow(
                fields.StockItemId.HasValue ? fields.StockItemId.Value : rule.StockItemId,
                fields.StockItemCategoryId.HasValue ? fields.StockItemCategoryId.Value : rule.StockItemCategoryId);
        }

        if (fields.MinResidualDays.HasValue || fields.MinResidualPercent.HasValue)
        {
            rule.Require(
                fields.MinResidualDays.HasValue ? fields.MinResidualDays.Value : rule.MinResidualDays,
                fields.MinResidualPercent.HasValue ? fields.MinResidualPercent.Value : rule.MinResidualPercent);
        }

        if (fields.EnforcementMode.Value is not null || fields.ReferenceDateType.Value is not null)
        {
            rule.Enforce(fields.EnforcementMode.Value ?? rule.EnforcementMode, fields.ReferenceDateType.Value ?? rule.ReferenceDateType);
        }

        rule.Configure(
            fields.Priority.Value ?? rule.Priority,
            fields.IsActive.Value ?? rule.IsActive,
            fields.Notes.HasValue ? fields.Notes.Value : rule.Notes);
        if (rule.CustomerId is null && rule.SalesChannel is null)
        {
            throw InventoryShelfLifeErrors.NoScope();
        }

        if (rule.MinResidualDays is null && rule.MinResidualPercent is null)
        {
            throw InventoryShelfLifeErrors.NoMinimum();
        }
    }
}
