// <copyright file="MarginLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Gives the names of the records behind the keys of the margin reports.</summary>
/// <param name="products">The products.</param>
/// <param name="families">The product families.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="agents">The sales representatives.</param>
/// <param name="centers">The cost centers.</param>
/// <param name="jobs">The jobs.</param>
public sealed class MarginLabels(
    IRepository<CatalogProduct> products,
    IRepository<ProductCategory> families,
    IRepository<Contact> contacts,
    IRepository<SalesRepresentative> agents,
    IRepository<ControllingCostCenter> centers,
    IRepository<ControllingJob> jobs)
{
    /// <summary>Resolves the names of keys of a dimension; a key without a record has none.</summary>
    /// <param name="dimension">The dimension.</param>
    /// <param name="keys">The keys.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by key.</returns>
    public Task<IReadOnlyDictionary<string, string>> ResolveAsync(string dimension, IReadOnlyCollection<string> keys, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(keys);
        return ResolveCoreAsync(dimension, keys, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, string>> ResolveCoreAsync(string dimension, IReadOnlyCollection<string> keys, CancellationToken cancellationToken)
    {
        var ids = keys.Select(k => Guid.TryParse(k, out var id) ? id : Guid.Empty).Where(id => id != Guid.Empty).ToList();
        if (ids.Count == 0)
        {
            return new Dictionary<string, string>(StringComparer.Ordinal);
        }

        var named = dimension switch
        {
            "product" => (await products.ListAsync(r => ids.Contains(r.Id), cancellationToken).ConfigureAwait(false)).Select(r => (r.Id, Name: $"{r.Sku} - {r.Name}")),
            "product_family" => (await families.ListAsync(r => ids.Contains(r.Id), cancellationToken).ConfigureAwait(false)).Select(r => (r.Id, r.Name)),
            "customer" => (await contacts.ListAsync(r => ids.Contains(r.Id), cancellationToken).ConfigureAwait(false)).Select(r => (r.Id, Name: r.DisplayName)),
            "agent" => (await agents.ListAsync(r => ids.Contains(r.Id), cancellationToken).ConfigureAwait(false)).Select(r => (r.Id, r.Name)),
            "job" => (await jobs.ListAsync(r => ids.Contains(r.Id), cancellationToken).ConfigureAwait(false)).Select(r => (r.Id, Name: $"{r.Code} - {r.Name}")),
            "cost_center" or "production_department" => (await centers.ListAsync(r => ids.Contains(r.Id), cancellationToken).ConfigureAwait(false)).Select(r => (r.Id, Name: $"{r.Code} - {r.Name}")),
            _ => [],
        };
        return named.ToDictionary(n => n.Id.ToString("D", CultureInfo.InvariantCulture), n => n.Name, StringComparer.Ordinal);
    }
}
