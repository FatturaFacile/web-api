// <copyright file="ListF24TaxCreditsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="ListF24TaxCreditsQuery"/>.</summary>
/// <param name="credits">The credit register.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListF24TaxCreditsQueryHandler(IRepository<F24TaxCredit> credits, IMapper mapper) : IRequestHandler<ListF24TaxCreditsQuery, IReadOnlyList<F24TaxCreditDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<F24TaxCreditDto>> Handle(ListF24TaxCreditsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<F24TaxCreditDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await credits.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return mapper.Map<IReadOnlyList<F24TaxCreditDto>>(rows.OrderByDescending(c => c.ReferenceYear, StringComparer.Ordinal).ThenBy(c => c.TaxCode, StringComparer.Ordinal).ToList());
    }
}
