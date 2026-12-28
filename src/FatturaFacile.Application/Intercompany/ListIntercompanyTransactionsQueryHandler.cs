// <copyright file="ListIntercompanyTransactionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="ListIntercompanyTransactionsQuery"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="links">The links.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListIntercompanyTransactionsQueryHandler(
    IntercompanyGroupScope scope,
    IRepository<IntercompanyTransactionLink> links,
    IGridQuery gridQuery,
    IntercompanyPresenter presenter)
    : IRequestHandler<ListIntercompanyTransactionsQuery, IntercompanyTransactionPage>
{
    /// <inheritdoc />
    public Task<IntercompanyTransactionPage> Handle(ListIntercompanyTransactionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IntercompanyTransactionSummaryDto Summarize(IReadOnlyList<IntercompanyTransactionLink> all) => new()
    {
        Total = all.Count,
        Drafted = all.Count(l => string.Equals(l.Status, IntercompanyVocabulary.Drafted, StringComparison.Ordinal)),
        Confirmed = all.Count(l => string.Equals(l.Status, IntercompanyVocabulary.Confirmed, StringComparison.Ordinal)),
        Reversed = all.Count(l => string.Equals(l.Status, IntercompanyVocabulary.Reversed, StringComparison.Ordinal)),
        Failed = all.Count(l => string.Equals(l.Status, IntercompanyVocabulary.Failed, StringComparison.Ordinal)),
        Unpaid = all.Count(l => string.Equals(l.PaymentStatus, IntercompanyVocabulary.Unpaid, StringComparison.Ordinal)),
        AmountByCurrency = all
            .GroupBy(l => l.Currency, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => IntercompanyNumbers.Amount(g.Sum(l => l.GrossAmount)), StringComparer.Ordinal),
    };

    private async Task<IntercompanyTransactionPage> HandleCoreAsync(ListIntercompanyTransactionsQuery request, CancellationToken cancellationToken)
    {
        var group = await scope.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        var source = links.Query().Where(l => l.GroupId == group.Id);
        if (request.Status is { } status)
        {
            source = source.Where(l => l.Status == status);
        }

        if (request.PaymentStatus is { } payment)
        {
            source = source.Where(l => l.PaymentStatus == payment);
        }

        if (request.SourceTenantId is { } issuer)
        {
            source = source.Where(l => l.SourceTenantId == issuer);
        }

        if (request.MirrorTenantId is { } receiver)
        {
            source = source.Where(l => l.MirrorTenantId == receiver);
        }

        var ordered = source.OrderByDescending(l => l.DocumentDate).ThenByDescending(l => l.CreatedAt).ThenByDescending(l => l.Id);
        var result = await gridQuery.ExecuteAsync(ordered, IntercompanyListings.Transactions, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var rows = result.IsValues ? [] : await presenter.TransactionsAsync(result.Page!.Items, cancellationToken).ConfigureAwait(false);
        var index = 0;
        var presented = result.Map(_ => rows[index++]);
        var all = await links.ListAsync(l => l.GroupId == group.Id, cancellationToken).ConfigureAwait(false);
        return new IntercompanyTransactionPage(presented, Summarize(all));
    }
}
