// <copyright file="ShelfLifeRuleDtoBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Serials;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Builds the DTOs of shelf-life rules with the names of their customer, item and item category.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="items">The stock items.</param>
/// <param name="categories">The stock item categories.</param>
public sealed class ShelfLifeRuleDtoBuilder(IRepository<Contact> contacts, IRepository<StockItem> items, IRepository<StockItemCategory> categories)
{
    /// <summary>
    /// Builds the DTOs of rules, in the order given.
    /// </summary>
    /// <param name="rules">The rules.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs.</returns>
    public Task<IReadOnlyList<CustomerShelfLifeRuleDto>> BuildAsync(IReadOnlyList<CustomerShelfLifeRule> rules, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rules);
        return BuildCoreAsync(rules, cancellationToken);
    }

    /// <summary>
    /// Builds the DTO of one rule.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public async Task<CustomerShelfLifeRuleDto> BuildOneAsync(CustomerShelfLifeRule rule, CancellationToken cancellationToken) =>
        (await BuildAsync([rule], cancellationToken).ConfigureAwait(false))[0];

    private static string? Lookup(IReadOnlyDictionary<Guid, string?> names, Guid? id) =>
        id is { } key && names.TryGetValue(key, out var name) ? name : null;

    private async Task<IReadOnlyList<CustomerShelfLifeRuleDto>> BuildCoreAsync(IReadOnlyList<CustomerShelfLifeRule> rules, CancellationToken cancellationToken)
    {
        if (rules.Count == 0)
        {
            return [];
        }

        var contactIds = rules.Where(r => r.CustomerId != null).Select(r => r.CustomerId!.Value).Distinct().ToArray();
        var itemIds = rules.Where(r => r.StockItemId != null).Select(r => r.StockItemId!.Value).Distinct().ToArray();
        var categoryIds = rules.Where(r => r.StockItemCategoryId != null).Select(r => r.StockItemCategoryId!.Value).Distinct().ToArray();
        var contactNames = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, StockSerialDtoBuilder.NameOf);
        var itemNames = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id, i => (string?)i.Name);
        var categoryNames = (await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => (string?)c.Name);
        return [.. rules.Select(r => CustomerShelfLifeRuleDto.From(r, Lookup(contactNames, r.CustomerId), Lookup(itemNames, r.StockItemId), Lookup(categoryNames, r.StockItemCategoryId)))];
    }
}
