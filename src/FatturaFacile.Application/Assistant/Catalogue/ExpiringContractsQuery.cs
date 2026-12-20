// <copyright file="ExpiringContractsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Assistant.Catalogue;

/// <summary>
/// Catalogue query: active contracts ending within the configured day window.
/// Currently covers supplier contracts; customer service contracts will be included once
/// the service-management module is migrated.
/// </summary>
/// <param name="supplierContracts">The supplier contract repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The date/time provider.</param>
public sealed class ExpiringContractsQuery(
    IRepository<SupplierContract> supplierContracts,
    IQueryExecutor executor,
    IDateTimeProvider clock) : ICatalogueQuery
{
    private static readonly IReadOnlyDictionary<string, CatalogueParameterRule> DefaultParameters =
        new Dictionary<string, CatalogueParameterRule>(StringComparer.Ordinal)
        {
            ["days"] = new(1, 730, 90),
        };

    /// <inheritdoc/>
    public string Key => "expiring_contracts";

    /// <inheritdoc/>
    public string Module => "contracts";

    /// <inheritdoc/>
    public string Description => "Customer and supplier contracts ending soon";

    /// <inheritdoc/>
    public IReadOnlyList<string> Keywords { get; } =
    [
        "contratti in scadenza",
        "contratti scadono",
        "expiring contracts",
        "contracts ending",
        "auslaufende verträge",
        "contrats arrivant à échéance",
    ];

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, CatalogueParameterRule> Parameters => DefaultParameters;

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> RunAsync(
        Guid tenantId,
        IReadOnlyDictionary<string, int> parameters,
        CancellationToken cancellationToken)
    {
        var days = parameters.GetValueOrDefault("days", 90);
        var from = DateOnly.FromDateTime(clock.UtcNow);
        var until = from.AddDays(days);

        var query = supplierContracts.Query()
            .Where(c => c.TenantId == tenantId
                && c.Status == SupplierContractStatuses.Active
                && c.EndsAt >= from
                && c.EndsAt <= until)
            .OrderBy(c => c.EndsAt)
            .Select(c => new { c.ContractNumber, c.Title, c.EndsAt });

        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);

        return
        [
            .. rows.Select(r => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["kind"] = "supplier",
                ["contract_number"] = r.ContractNumber,
                ["title"] = r.Title,
                ["end_date"] = r.EndsAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            }),
        ];
    }
}
