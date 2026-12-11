// <copyright file="InventoryShelfLifeErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The refusals of the shelf-life rules. The code of each error is also the suffix of its translation key "problems.{code}".
/// </summary>
public static class InventoryShelfLifeErrors
{
    /// <summary>
    /// The code of the refusal of a rule that names neither a customer nor a sales channel.
    /// </summary>
    public const string ScopeRequired = "inventory_shelf_life_scope_required";

    /// <summary>
    /// The code of the refusal of a rule that asks for neither residual days nor a residual percent.
    /// </summary>
    public const string MinimumRequired = "inventory_shelf_life_minimum_required";

    /// <summary>
    /// The message that asks for a customer when no sales channel is given.
    /// </summary>
    public const string CustomerRequiredMessage = "The customer id field is required when sales channel is not present.";

    /// <summary>
    /// The message that asks for a sales channel when no customer is given.
    /// </summary>
    public const string ChannelRequiredMessage = "The sales channel field is required when customer id is not present.";

    /// <summary>
    /// The message that asks for residual days when no percent is given.
    /// </summary>
    public const string DaysRequiredMessage = "The min residual days field is required when min residual percent is not present.";

    /// <summary>
    /// The message that asks for a residual percent when no days are given.
    /// </summary>
    public const string PercentRequiredMessage = "The min residual percent field is required when min residual days is not present.";

    /// <summary>
    /// Creates the refusal of a rule that names neither a customer nor a sales channel.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException NoScope() =>
        new(ScopeRequired, "customer_id", CustomerRequiredMessage);

    /// <summary>
    /// Creates the refusal of a rule that asks for neither residual days nor a residual percent.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException NoMinimum() =>
        new(MinimumRequired, "min_residual_days", DaysRequiredMessage);
}
