// <copyright file="RmaQueueNarrower.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Queue;

/// <summary>
/// Applies the filters of the queue to the returns of the engine (Laravel "GetRmaInspectionQueueQuery::filtered").
/// </summary>
/// <param name="rmas">The returns.</param>
/// <param name="contacts">The customers.</param>
/// <param name="clock">The clock.</param>
public sealed class RmaQueueNarrower(IRepository<RmaAuthorization> rmas, IRepository<Contact> contacts, IDateTimeProvider clock)
{
    /// <summary>
    /// Gets the returns that match the filters.
    /// </summary>
    /// <param name="filter">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query over the matching returns.</returns>
    public Task<IQueryable<RmaAuthorization>> NarrowAsync(RmaQueueFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return NarrowCoreAsync(filter, cancellationToken);
    }

    private static IQueryable<RmaAuthorization> Exact(IQueryable<RmaAuthorization> source, RmaQueueFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Channel))
        {
            var channel = filter.Channel.Trim();
            source = source.Where(r => r.ReturnChannel == channel);
        }

        if (!string.IsNullOrWhiteSpace(filter.CarrierCode))
        {
            var carrier = filter.CarrierCode.Trim();
            source = source.Where(r => r.CarrierCode == carrier);
        }

        if (!string.IsNullOrWhiteSpace(filter.FiscalCountry))
        {
            var country = filter.FiscalCountry.Trim();
            source = source.Where(r => r.FiscalCountry == country);
        }

        if (Guid.TryParse(filter.LegalEntityId, out var legalEntityId))
        {
            source = source.Where(r => r.LegalEntityId == legalEntityId);
        }

        return Guid.TryParse(filter.CustomerId, out var customerId) ? source.Where(r => r.CustomerId == customerId) : source;
    }

    private static IQueryable<RmaAuthorization> Statuses(IQueryable<RmaAuthorization> source, RmaQueueFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Stage) && RmaEngineStatuses.Stages.TryGetValue(filter.Stage.Trim(), out var stage))
        {
            var inStage = stage.ToArray();
            source = source.Where(r => inStage.Contains(r.Status));
        }

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            var listed = filter.Status.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            source = source.Where(r => listed.Contains(r.Status));
        }

        return source;
    }

    private async Task<IQueryable<RmaAuthorization>> NarrowCoreAsync(RmaQueueFilter filter, CancellationToken cancellationToken)
    {
        var source = Exact(Statuses(rmas.Query(), filter), filter);
        if (int.TryParse(filter.AgingDays, NumberStyles.None, CultureInfo.InvariantCulture, out var days))
        {
            var cutoff = clock.UtcNow.AddDays(-days);
            source = source.Where(r => r.RequestedAt <= cutoff && r.Status != RmaEngineStatuses.Settled && r.Status != RmaEngineStatuses.Rejected);
        }

        if (RmaQueueFilter.TryDay(filter.From, out var from))
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            source = source.Where(r => r.RequestedAt >= start);
        }

        if (RmaQueueFilter.TryDay(filter.To, out var to))
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            source = source.Where(r => r.RequestedAt < end);
        }

        if (string.IsNullOrWhiteSpace(filter.Search))
        {
            return source;
        }

        var term = filter.Search.Trim().ToLowerInvariant();
        var named = (await contacts.ListAsync(c => (c.CompanyName != null && c.CompanyName.ToLowerInvariant().Contains(term)) || (c.LastName != null && c.LastName.ToLowerInvariant().Contains(term)), cancellationToken).ConfigureAwait(false))
            .Select(c => c.Id)
            .ToList();
        return source.Where(r => r.RmaNumber.ToLowerInvariant().Contains(term) || (r.TrackingNumber != null && r.TrackingNumber.ToLowerInvariant().Contains(term)) || named.Contains(r.CustomerId));
    }
}
