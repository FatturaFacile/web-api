// <copyright file="ShelfLifeRuleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The validation rules of the fields of a shelf-life rule, shared by the creation and the change.
/// </summary>
public static class ShelfLifeRuleRules
{
    private const decimal MaxPercent = 100m;
    private const int PercentDecimals = 2;

    /// <summary>
    /// Adds the rules that both the creation and the change apply.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator to add the rules to.</param>
    /// <param name="contacts">The contacts.</param>
    /// <param name="items">The stock items.</param>
    /// <param name="categories">The stock item categories.</param>
    public static void AddFieldRules<T>(this AbstractValidator<T> validator, IRepository<Contact> contacts, IRepository<StockItem> items, IRepository<StockItemCategory> categories)
        where T : IShelfLifeRuleFields
    {
        ArgumentNullException.ThrowIfNull(validator);
        validator.Exists(c => c.CustomerId.Value, "customer_id", contacts);
        validator.OneOf(c => c.SalesChannel.Value, "sales_channel", CustomerShelfLifeRule.SalesChannels);
        validator.Exists(c => c.StockItemId.Value, "stock_item_id", items);
        validator.Exists(c => c.StockItemCategoryId.Value, "stock_item_category_id", categories);
        validator.BetweenInt(c => c.MinResidualDays.Value, "min_residual_days", 0, CustomerShelfLifeRule.MaxResidualDays);
        validator.Between(c => c.MinResidualPercent.Value, "min_residual_percent", min: 0m, max: MaxPercent);
        _ = validator.RuleFor(c => c.MinResidualPercent.Value)
            .Must(v => v is null || decimal.Round(v.Value, PercentDecimals, MidpointRounding.AwayFromZero) == v.Value)
            .WithMessage($"The {InventoryRules.Label("min_residual_percent")} field must have 0-{PercentDecimals} decimal places.")
            .OverridePropertyName("min_residual_percent");
        validator.OneOf(c => c.EnforcementMode.Value, "enforcement_mode", CustomerShelfLifeRule.EnforcementModes);
        validator.OneOf(c => c.ReferenceDateType.Value, "reference_date_type", CustomerShelfLifeRule.ReferenceDates);
        validator.BetweenInt(c => c.Priority.Value, "priority", -CustomerShelfLifeRule.MaxPriority, CustomerShelfLifeRule.MaxPriority);
        validator.MaxLength(c => c.Notes.Value, "notes", CustomerShelfLifeRule.NotesMaxLength);
    }
}
