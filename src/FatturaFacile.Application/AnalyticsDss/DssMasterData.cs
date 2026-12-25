// <copyright file="DssMasterData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Reads the legal entities and the names behind identifiers.</summary>
/// <param name="companies">The companies.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="costCenters">The cost centers.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="tenant">The current tenant.</param>
public sealed class DssMasterData(
    IRepository<Company> companies,
    IRepository<Tenant> tenants,
    IRepository<CostCenter> costCenters,
    IRepository<Contact> contacts,
    ITenantProvider tenant)
{
    /// <summary>The legal entities of the tenant.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The directory.</returns>
    internal async Task<DssDirectory> DirectoryAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId ?? Guid.Empty;
        var record = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        var rows = await companies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);

        return new DssDirectory(
            tenantId,
            record?.Name ?? string.Empty,
            record?.DefaultCurrency ?? DssVocabulary.Chf,
            rows.ToDictionary(c => c.Id, c => (Name: c.LegalName, c.Currency)));
    }

    /// <summary>Replaces cost center keys by their names.</summary>
    /// <param name="labels">The labels by key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    internal async Task CostCenterNamesAsync(Dictionary<string, string> labels, CancellationToken cancellationToken)
    {
        foreach (var center in await costCenters.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
        {
            var key = center.Id.ToString();
            if (labels.ContainsKey(key))
            {
                labels[key] = center.Name;
            }
        }
    }

    /// <summary>The display names of contacts.</summary>
    /// <param name="ids">The contacts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by identifier.</returns>
    internal async Task<IReadOnlyDictionary<Guid, string>> ContactNamesAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.Distinct().ToList();
        var rows = await contacts.ListAsync(c => wanted.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(c => c.Id, c => c.DisplayName);
    }
}
