// <copyright file="ListLedgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Handles <see cref="ListLedgerQuery"/>: the entries of the selection by accrual date (latest first) and identifier, one page of
/// them, and the totals of the whole selection (Laravel "ListLedgerHandler").
/// </summary>
/// <param name="entries">The entries.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="reader">The ledger reader.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListLedgerQueryHandler(IRepository<CommissionEntry> entries, IRepository<Invoice> invoices, LedgerReader reader, IQueryExecutor executor)
    : IRequestHandler<ListLedgerQuery, LedgerPageDto>
{
    /// <summary>The page size when none is requested.</summary>
    public const int DefaultPerPage = 25;

    /// <inheritdoc/>
    public Task<LedgerPageDto> Handle(ListLedgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static LedgerTotalsDto TotalsOf(IReadOnlyList<CommissionEntry> all)
    {
        var blocked = all
            .Where(e => string.Equals(e.AccrualBasis, AccrualBases.Collected, StringComparison.Ordinal) && EntryStatuses.Waiting.Contains(e.Status, StringComparer.Ordinal))
            .Sum(e => Math.Max(0m, e.EffectiveAmount - e.EligibleAmount));
        return new LedgerTotalsDto(
            Format(all.Sum(e => e.EffectiveAmount)),
            Format(all.Sum(e => e.EligibleAmount)),
            Format(all.Sum(e => e.SettledAmount)),
            Format(blocked));
    }

    private static string Format(decimal value) => DecimalText.Format(CommissionMath.Round(value), DecimalText.AmountScale);

    private async Task<LedgerPageDto> HandleCoreAsync(ListLedgerQuery query, CancellationToken cancellationToken)
    {
        var agent = QueryText.Uuid(query.AgentProfileId);
        var status = QueryText.Clean(query.Status);
        var basis = QueryText.Clean(query.AccrualBasis);
        var from = QueryText.Date(query.From);
        var to = QueryText.Date(query.To);
        var perPage = QueryText.WholeNumber(query.PerPage) ?? DefaultPerPage;
        var page = QueryText.WholeNumber(query.Page) is { } requested and >= 1 ? requested : 1;
        var selection = entries.Query();
        if (agent is { } agentId)
        {
            selection = selection.Where(e => e.AgentProfileId == agentId);
        }

        if (status is not null)
        {
            selection = selection.Where(e => e.Status == status);
        }

        if (basis is not null)
        {
            selection = selection.Where(e => e.AccrualBasis == basis);
        }

        if (from is { } first)
        {
            selection = selection.Where(e => e.AccruedOn >= first);
        }

        if (to is { } last)
        {
            selection = selection.Where(e => e.AccruedOn <= last);
        }

        if (QueryText.Clean(query.Search) is { } search)
        {
            var invoiceIds = (await invoices.ListAsync(i => i.InvoiceNumber.Contains(search), cancellationToken).ConfigureAwait(false)).Select(i => i.Id).ToList();
            selection = selection.Where(e => invoiceIds.Contains(e.InvoiceId));
        }

        var all = await executor.ToListAsync(selection, cancellationToken).ConfigureAwait(false);
        var skipped = (long)(page - 1) * perPage;
        var rows = skipped >= all.Count
            ? []
            : all
                .OrderByDescending(e => e.AccruedOn)
                .ThenBy(e => e.Id.ToString(), StringComparer.Ordinal)
                .Skip((int)skipped)
                .Take(perPage)
                .ToList();
        var items = await reader.AssembleAsync(rows, withMovements: false, cancellationToken).ConfigureAwait(false);
        return new LedgerPageDto(items, page, Math.Max(1, (int)Math.Ceiling(all.Count / (double)perPage)), perPage, all.Count, TotalsOf(all));
    }
}
