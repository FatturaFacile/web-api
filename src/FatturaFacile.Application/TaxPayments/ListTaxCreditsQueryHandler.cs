// <copyright file="ListTaxCreditsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="ListTaxCreditsQuery"/>.</summary>
/// <param name="credits">The credits.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTaxCreditsQueryHandler(IRepository<TaxCredit> credits, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListTaxCreditsQuery, GridResult<TaxCreditDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TaxCreditDto>> Handle(ListTaxCreditsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TaxCreditDto>> HandleCoreAsync(ListTaxCreditsQuery request, CancellationToken cancellationToken)
    {
        var ordered = credits.Query().OrderByDescending(c => c.CreditYear).ThenBy(c => c.TaxCode).ThenBy(c => c.Id);
        var result = await gridQuery.ExecuteAsync(ordered, TaxPaymentListings.Credits, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<TaxCreditDto>);
    }
}
