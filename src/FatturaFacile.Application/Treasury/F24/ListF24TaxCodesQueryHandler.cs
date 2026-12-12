// <copyright file="ListF24TaxCodesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="ListF24TaxCodesQuery"/>.</summary>
/// <param name="mapper">The mapper.</param>
public sealed class ListF24TaxCodesQueryHandler(IMapper mapper) : IRequestHandler<ListF24TaxCodesQuery, IReadOnlyList<F24TaxCodeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<F24TaxCodeDto>> Handle(ListF24TaxCodesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var codes = F24TaxCodeCatalog.All.Where(c => string.IsNullOrEmpty(request.Section) || string.Equals(c.Section, request.Section, StringComparison.Ordinal));
        return Task.FromResult(mapper.Map<IReadOnlyList<F24TaxCodeDto>>(codes.ToList()));
    }
}
