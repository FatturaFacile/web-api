// <copyright file="ShelfLifeRuleResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Finds the minimum residual shelf life a sale of an item asks for (the legacy "ShelfLifeRuleResolver"): the most specific active rule
/// of the customer or of the sales channel, else the defaults of the item, else nothing.
/// </summary>
/// <param name="rules">The customer and channel rules.</param>
public sealed class ShelfLifeRuleResolver(IRepository<CustomerShelfLifeRule> rules)
{
    /// <summary>
    /// Gets the day a requirement measures the residual shelf life at.
    /// </summary>
    /// <param name="requirement">The requirement.</param>
    /// <param name="order">The sales order of the sale, if any.</param>
    /// <param name="today">The day of the shipment.</param>
    /// <returns>The reference day.</returns>
    public static DateOnly ReferenceDate(ShelfLifeRequirement requirement, SalesOrder? order, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(requirement);
        return requirement.ReferenceDateType switch
        {
            CustomerShelfLifeRule.OrderDate => order?.Date ?? today,
            CustomerShelfLifeRule.DeliveryDate => order?.DueDate ?? today,
            _ => today,
        };
    }

    /// <summary>
    /// Gets the earliest governing date a lot can have to meet a requirement that comes from a rule.
    /// </summary>
    /// <param name="requirement">The requirement.</param>
    /// <param name="item">The stock item.</param>
    /// <param name="reference">The reference day.</param>
    /// <returns>The earliest date, or <see langword="null"/> when the requirement is not a rule or asks for nothing.</returns>
    public static DateOnly? ExpiryFloor(ShelfLifeRequirement requirement, StockItem item, DateOnly reference)
    {
        ArgumentNullException.ThrowIfNull(requirement);
        ArgumentNullException.ThrowIfNull(item);
        if (!string.Equals(requirement.Source, ShelfLifeRequirement.RuleSource, StringComparison.Ordinal))
        {
            return null;
        }

        var days = requirement.MinResidualDays ?? 0;
        if (requirement.MinResidualPercent is { } percent && item.ShelfLifeDays is > 0)
        {
            days = Math.Max(days, (int)Math.Ceiling(percent * item.ShelfLifeDays.Value / 100m));
        }

        return days > 0 ? reference.AddDays(days) : null;
    }

    /// <summary>
    /// Resolves the requirement of a sale.
    /// </summary>
    /// <param name="item">The stock item.</param>
    /// <param name="customerId">The customer, if known.</param>
    /// <param name="salesChannel">The sales channel, if known.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requirement.</returns>
    public Task<ShelfLifeRequirement> ResolveAsync(StockItem item, Guid? customerId, string? salesChannel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return ResolveCoreAsync(item, customerId, salesChannel, cancellationToken);
    }

    private static ShelfLifeRequirement FromRule(CustomerShelfLifeRule rule) =>
        new(ShelfLifeRequirement.RuleSource, rule.Id, rule.MinResidualDays, rule.MinResidualPercent, rule.EnforcementMode, rule.ReferenceDateType);

    private static ShelfLifeRequirement FromItem(StockItem item)
    {
        int? days = item.MinRemainingShelfLifeDays > 0 ? item.MinRemainingShelfLifeDays : null;
        var percent = item.DefaultMinResidualPercent;
        return days is null && percent is null
            ? ShelfLifeRequirement.None
            : new ShelfLifeRequirement(ShelfLifeRequirement.ItemDefaultSource, RuleId: null, days, percent, CustomerShelfLifeRule.WarnWithOverride, CustomerShelfLifeRule.ShipmentDate);
    }

    private static bool ByCustomer(CustomerShelfLifeRule rule, Guid? customerId) => customerId is not null && rule.CustomerId == customerId;

    private static bool ByChannel(CustomerShelfLifeRule rule, string? salesChannel) =>
        salesChannel is not null && rule.CustomerId is null && string.Equals(rule.SalesChannel, salesChannel, StringComparison.Ordinal);

    private static bool ForSale(CustomerShelfLifeRule rule, Guid? customerId, string? salesChannel) =>
        ByCustomer(rule, customerId) || ByChannel(rule, salesChannel);

    private static bool Unscoped(CustomerShelfLifeRule rule) => rule.StockItemId is null && rule.StockItemCategoryId is null;

    private static bool ByCategory(CustomerShelfLifeRule rule, StockItem item) => rule.StockItemId is null && rule.StockItemCategoryId == item.CategoryId;

    private static bool ForItem(CustomerShelfLifeRule rule, StockItem item) =>
        Unscoped(rule) || rule.StockItemId == item.Id || ByCategory(rule, item);

    private async Task<ShelfLifeRequirement> ResolveCoreAsync(StockItem item, Guid? customerId, string? salesChannel, CancellationToken cancellationToken)
    {
        if (customerId is null && salesChannel is null)
        {
            return FromItem(item);
        }

        var active = await rules.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false);
        var match = active
            .Where(r => ForSale(r, customerId, salesChannel) && ForItem(r, item))
            .OrderBy(r => r.SpecificityTier)
            .ThenByDescending(r => r.Priority)
            .ThenBy(r => r.Id)
            .FirstOrDefault();
        return match is null ? FromItem(item) : FromRule(match);
    }
}
