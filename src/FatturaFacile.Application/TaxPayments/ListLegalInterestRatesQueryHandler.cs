// <copyright file="ListLegalInterestRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="ListLegalInterestRatesQuery"/>.</summary>
/// <param name="rates">The rates.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListLegalInterestRatesQueryHandler(IRepository<TaxLegalInterestRate> rates, IMapper mapper)
    : IRequestHandler<ListLegalInterestRatesQuery, IReadOnlyList<LegalInterestRateDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<LegalInterestRateDto>> Handle(ListLegalInterestRatesQuery request, CancellationToken cancellationToken)
    {
        var rows = await rates.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(r => r.ValidFrom).Select(mapper.Map<LegalInterestRateDto>)];
    }
}
