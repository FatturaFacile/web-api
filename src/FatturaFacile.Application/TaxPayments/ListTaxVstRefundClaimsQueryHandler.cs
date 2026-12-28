// <copyright file="ListTaxVstRefundClaimsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="ListTaxVstRefundClaimsQuery"/>.</summary>
/// <param name="records">The stored rows.</param>
/// <param name="store">The presentation.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListTaxVstRefundClaimsQueryHandler(IRepository<TaxVstRefundClaim> records, TaxVstStore store, IGridQuery gridQuery)
    : IRequestHandler<ListTaxVstRefundClaimsQuery, GridResult<TaxVstRefundClaimDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TaxVstRefundClaimDto>> Handle(ListTaxVstRefundClaimsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TaxVstRefundClaimDto>> HandleCoreAsync(ListTaxVstRefundClaimsQuery request, CancellationToken cancellationToken)
    {
        var query = records.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(r => r.Status == status);
        }

        if (request.TaxYear is { } year)
        {
            query = query.Where(r => r.ClaimYear == year);
        }

        var ordered = query.OrderByDescending(r => r.DueDate).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, TaxPaymentListings.VstRefundClaims, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(store.Present);
    }
}
