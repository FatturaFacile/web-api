// <copyright file="GetClmCancellationRadarQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Handles <see cref="GetClmCancellationRadarQuery"/>.
/// </summary>
/// <param name="contracts">The contracts.</param>
/// <param name="obligations">The obligations.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class GetClmCancellationRadarQueryHandler(
    IRepository<ClmContractAgreement> contracts,
    IRepository<ClmContractObligation> obligations,
    ITenantCalendar calendar) : IRequestHandler<GetClmCancellationRadarQuery, ClmRadarDto>
{
    private static readonly string[] RadarBuckets = [ClmRadarBuckets.Critical30, ClmRadarBuckets.Warning60, ClmRadarBuckets.Watch90, ClmRadarBuckets.Overdue];

    /// <inheritdoc/>
    public Task<ClmRadarDto> Handle(GetClmCancellationRadarQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ClmRadarBucketDto Summarize(IReadOnlyList<ClmRadarContractDto> items) =>
        new(
            items.Count,
            items.Sum(i => decimal.Parse(i.TotalContractValue, CultureInfo.InvariantCulture)).ToString("0.00", CultureInfo.InvariantCulture),
            items);

    private async Task<ClmRadarDto> HandleCoreAsync(GetClmCancellationRadarQuery request, CancellationToken cancellationToken)
    {
        var today = request.AsOf ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var legalEntity = request.LegalEntityId;
        var rows = (await contracts.ListAsync(
                c => c.LastValidCancellationDate != null && (legalEntity == null || c.LegalEntityId == legalEntity),
                cancellationToken).ConfigureAwait(false))
            .Where(c => ClmContractStatuses.CanReceiveNotice(c.Status))
            .OrderBy(c => c.LastValidCancellationDate)
            .ToList();
        var buckets = RadarBuckets.ToDictionary(b => b, _ => new List<ClmRadarContractDto>(), StringComparer.Ordinal);
        foreach (var contract in rows)
        {
            var bucket = ClmCancellationDeadline.ClassifyBucket(contract.LastValidCancellationDate, today);
            if (bucket is null || !buckets.TryGetValue(bucket, out var list))
            {
                continue;
            }

            list.Add(new ClmRadarContractDto(
                contract.Id,
                contract.ContractNumber,
                contract.Title,
                contract.CounterpartyType,
                contract.CounterpartyName,
                contract.Category,
                contract.RenewalType,
                contract.LastValidCancellationDate,
                ClmCancellationDeadline.DaysRemaining(contract.LastValidCancellationDate, today),
                ContractAmounts.Format4(contract.TotalContractValue),
                contract.Currency));
        }

        var overdue = await obligations.CountAsync(
            o => o.Status == ClmObligationStatuses.Overdue
                || ((o.Status == ClmObligationStatuses.Pending || o.Status == ClmObligationStatuses.InProgress) && o.DueDate < today),
            cancellationToken).ConfigureAwait(false);
        return new ClmRadarDto(
            today,
            overdue,
            RadarBuckets.ToDictionary(b => b, b => Summarize(buckets[b]), StringComparer.Ordinal));
    }
}
