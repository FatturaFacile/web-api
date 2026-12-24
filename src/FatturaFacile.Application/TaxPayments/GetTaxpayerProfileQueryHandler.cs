// <copyright file="GetTaxpayerProfileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="GetTaxpayerProfileQuery"/>.</summary>
/// <param name="profiles">The profiles.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetTaxpayerProfileQueryHandler(TaxpayerProfiles profiles, IMapper mapper) : IRequestHandler<GetTaxpayerProfileQuery, TaxpayerProfileDto>
{
    /// <inheritdoc/>
    public async Task<TaxpayerProfileDto> Handle(GetTaxpayerProfileQuery request, CancellationToken cancellationToken) =>
        mapper.Map<TaxpayerProfileDto>(await profiles.CurrentAsync(cancellationToken).ConfigureAwait(false));
}
