// <copyright file="ListRecipientSettlementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="ListRecipientSettlementsQuery"/>.</summary>
/// <param name="settlements">The settlements.</param>
/// <param name="profiles">The recipients.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="views">The responses.</param>
public sealed class ListRecipientSettlementsQueryHandler(
    IRepository<RecipientSettlement> settlements,
    IRepository<RecipientProfile> profiles,
    IGridQuery gridQuery,
    RecipientSettlementViews views)
    : IRequestHandler<ListRecipientSettlementsQuery, GridResult<RecipientSettlementDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RecipientSettlementDto>> Handle(ListRecipientSettlementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<RecipientSettlement> Filter(IQueryable<RecipientSettlement> query, ListRecipientSettlementsQuery request)
    {
        if (request.RecipientProfileId is { } id)
        {
            query = query.Where(s => s.RecipientProfileId == id);
        }

        if (!string.IsNullOrEmpty(request.Regime))
        {
            var regime = request.Regime;
            query = query.Where(s => s.Regime == regime);
        }

        if (!string.IsNullOrEmpty(request.Jurisdiction))
        {
            var jurisdiction = request.Jurisdiction;
            query = query.Where(s => s.Jurisdiction == jurisdiction);
        }

        if (request.TaxYear is { } year)
        {
            query = query.Where(s => s.TaxYear == year);
        }

        if (!string.IsNullOrEmpty(request.AccrualMonth))
        {
            var month = request.AccrualMonth;
            query = query.Where(s => s.AccrualMonth == month);
        }

        return query;
    }

    private async Task<GridResult<RecipientSettlementDto>> HandleCoreAsync(ListRecipientSettlementsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Filter(settlements.Query(), request).OrderByDescending(s => s.PaymentDate).ThenByDescending(s => s.CreatedAt).ThenByDescending(s => s.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RecipientListings.Settlements, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var recipients = await profiles.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var names = recipients.ToDictionary(p => p.Id);
        return result.Map(s => views.Present(s, names.GetValueOrDefault(s.RecipientProfileId)));
    }
}
