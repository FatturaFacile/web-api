// <copyright file="SdsLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Reads the delivery ledger.</summary>
/// <param name="deliveries">The entries.</param>
/// <param name="revisions">The revisions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SdsLedger(IRepository<CustomerSdsDelivery> deliveries, IRepository<SdsDocumentRevision> revisions, IMapper mapper)
{
    /// <summary>Lists the matching entries, the newest first.</summary>
    /// <param name="filter">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries.</returns>
    public Task<IReadOnlyList<SdsDeliveryDto>> ReadAsync(SdsLedgerFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return ReadCoreAsync(filter, cancellationToken);
    }

    private static bool IsOfParties(CustomerSdsDelivery delivery, SdsLedgerFilter filter) =>
        delivery.CustomerId == (filter.CustomerId ?? delivery.CustomerId) && delivery.ProductId == (filter.ProductId ?? delivery.ProductId);

    private static bool IsOfKind(CustomerSdsDelivery delivery, SdsLedgerFilter filter) =>
        string.Equals(delivery.DeliveryStatus, filter.Status ?? delivery.DeliveryStatus, StringComparison.Ordinal)
        && string.Equals(delivery.TriggerType, filter.Trigger ?? delivery.TriggerType, StringComparison.Ordinal);

    private static bool IsInPeriod(CustomerSdsDelivery delivery, SdsLedgerFilter filter)
    {
        var day = DateOnly.FromDateTime(delivery.CreatedAt ?? default);
        return day >= (filter.From ?? DateOnly.MinValue) && day <= (filter.To ?? DateOnly.MaxValue);
    }

    private async Task<IReadOnlyList<SdsDeliveryDto>> ReadCoreAsync(SdsLedgerFilter filter, CancellationToken cancellationToken)
    {
        var all = await deliveries.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var found = all
            .Where(d => IsOfParties(d, filter) && IsOfKind(d, filter) && IsInPeriod(d, filter))
            .OrderByDescending(d => d.CreatedAt)
            .ToList();
        var revisionIds = found.Select(d => d.SdsDocumentRevisionId).Distinct().ToList();
        var versions = (await revisions.ListAsync(r => revisionIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id, r => r.VersionNumber);
        return [.. found.Select(d => mapper.Map<SdsDeliveryDto>(d) with { RevisionVersion = versions.GetValueOrDefault(d.SdsDocumentRevisionId) })];
    }
}
