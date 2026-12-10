// <copyright file="ListClmContractsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Handles <see cref="ListClmContractsQuery"/>: contracts without a notice deadline come last, the others by deadline, then
/// the newest first.
/// </summary>
/// <param name="contracts">The contracts.</param>
/// <param name="clauses">The contract clauses.</param>
/// <param name="obligations">The obligations.</param>
/// <param name="links">The linked records.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class ListClmContractsQueryHandler(
    IRepository<ClmContractAgreement> contracts,
    IRepository<ClmContractClause> clauses,
    IRepository<ClmContractObligation> obligations,
    IRepository<ClmLinkedRecord> links,
    IGridQuery gridQuery,
    ClmPresenter presenter,
    ITenantCalendar calendar) : IRequestHandler<ListClmContractsQuery, GridResult<ClmContractDto>>
{
    private const int Bucket30 = 30;
    private const int Bucket31 = 31;
    private const int Bucket60 = 60;
    private const int Bucket61 = 61;
    private const int Bucket90 = 90;

    /// <inheritdoc/>
    public Task<GridResult<ClmContractDto>> Handle(ListClmContractsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<ClmContractAgreement> InBucket(IQueryable<ClmContractAgreement> query, string radarBucket, DateOnly today) =>
        radarBucket switch
        {
            ClmRadarBuckets.Critical30 => Between(query, today, today.AddDays(Bucket30)),
            ClmRadarBuckets.Warning60 => Between(query, today.AddDays(Bucket31), today.AddDays(Bucket60)),
            ClmRadarBuckets.Watch90 => Between(query, today.AddDays(Bucket61), today.AddDays(Bucket90)),
            ClmRadarBuckets.Overdue => query.Where(c => c.LastValidCancellationDate != null && c.LastValidCancellationDate < today),
            _ => query.Where(c => c.LastValidCancellationDate != null),
        };

    private static IQueryable<ClmContractAgreement> Between(IQueryable<ClmContractAgreement> query, DateOnly from, DateOnly to) =>
        query.Where(c => c.LastValidCancellationDate != null && c.LastValidCancellationDate >= from && c.LastValidCancellationDate <= to);

    private static IQueryable<ClmContractAgreement> Narrow(IQueryable<ClmContractAgreement> query, ClmContractFilter filter, DateOnly today)
    {
        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            var status = filter.Status;
            query = query.Where(c => c.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            var category = filter.Category;
            query = query.Where(c => c.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(filter.CounterpartyType))
        {
            var type = filter.CounterpartyType;
            query = query.Where(c => c.CounterpartyType == type);
        }

        if (filter.CounterpartyId is { } counterparty)
        {
            query = query.Where(c => c.CounterpartyId == counterparty);
        }

        if (filter.LegalEntityId is { } legalEntity)
        {
            query = query.Where(c => c.LegalEntityId == legalEntity);
        }

        if (!string.IsNullOrWhiteSpace(filter.Currency))
        {
            var currency = filter.Currency.ToUpperInvariant();
            query = query.Where(c => c.Currency == currency);
        }

        if (!string.IsNullOrWhiteSpace(filter.IndexationRule))
        {
            var rule = filter.IndexationRule;
            query = query.Where(c => c.IndexationRule == rule);
        }

        if (!string.IsNullOrWhiteSpace(filter.GoverningLaw))
        {
            var law = filter.GoverningLaw;
            query = query.Where(c => c.GoverningLaw == law);
        }

        if (filter.RequiresDoubleSignatureArt1341 is { } requiresDouble)
        {
            query = query.Where(c => c.RequiresDoubleSignatureArt1341 == requiresDouble);
        }

        if (filter.DeadlineWithinDays is { } days)
        {
            query = Between(query, today, today.AddDays(days));
        }

        if (!string.IsNullOrWhiteSpace(filter.RadarBucket))
        {
            query = InBucket(query, filter.RadarBucket, today);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var text = filter.Search.Trim().ToLowerInvariant();
            query = query.Where(c => c.ContractNumber.ToLowerInvariant().Contains(text) || c.Title.ToLowerInvariant().Contains(text) || (c.CounterpartyName != null && c.CounterpartyName.ToLowerInvariant().Contains(text)));
        }

        return query;
    }

    private async Task<GridResult<ClmContractDto>> HandleCoreAsync(ListClmContractsQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var source = Narrow(contracts.Query(), request.Filter, today)
            .OrderBy(c => c.LastValidCancellationDate == null)
            .ThenBy(c => c.LastValidCancellationDate)
            .ThenByDescending(c => c.CreatedAt);
        var result = await gridQuery.ExecuteAsync(source, ClmContractGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ClmContractDto>(values);
        }

        var page = result.Page!;
        var ids = page.Items.Select(c => c.Id).ToList();
        var clauseCounts = (await clauses.ListAsync(c => ids.Contains(c.ContractId), cancellationToken).ConfigureAwait(false)).GroupBy(c => c.ContractId).ToDictionary(g => g.Key, g => g.Count());
        var obligationCounts = (await obligations.ListAsync(o => ids.Contains(o.ContractId), cancellationToken).ConfigureAwait(false)).GroupBy(o => o.ContractId).ToDictionary(g => g.Key, g => g.Count());
        var linkCounts = (await links.ListAsync(l => ids.Contains(l.ContractId), cancellationToken).ConfigureAwait(false)).GroupBy(l => l.ContractId).ToDictionary(g => g.Key, g => g.Count());
        var owners = new Dictionary<Guid, string?>();
        var views = new List<ClmContractDto>(page.Items.Count);
        foreach (var contract in page.Items)
        {
            string? ownerName = null;
            if (contract.OwnerUserId is { } owner && !owners.TryGetValue(owner, out ownerName))
            {
                ownerName = await presenter.OwnerNameAsync(owner, cancellationToken).ConfigureAwait(false);
                owners[owner] = ownerName;
            }

            views.Add(ClmPresenter.PresentBase(contract, today) with
            {
                OwnerName = ownerName,
                ObligationsCount = obligationCounts.GetValueOrDefault(contract.Id),
                ClausesCount = clauseCounts.GetValueOrDefault(contract.Id),
                LinkedRecordsCount = linkCounts.GetValueOrDefault(contract.Id),
            });
        }

        return GridResult.FromPage(new GridPagedResult<ClmContractDto>(views, page.Total, page.CurrentPage, page.PerPage));
    }
}
