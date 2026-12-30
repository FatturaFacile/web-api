// <copyright file="GetTaxSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="GetTaxSettingsQuery"/>; a company without stored settings gets the defaults of its profile.</summary>
/// <param name="tracker">The settings.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetTaxSettingsQueryHandler(TaxThresholdTracker tracker, IMapper mapper) : IRequestHandler<GetTaxSettingsQuery, TaxSettingsDto>
{
    /// <inheritdoc/>
    public async Task<TaxSettingsDto> Handle(GetTaxSettingsQuery request, CancellationToken cancellationToken) =>
        mapper.Map<TaxSettingsDto>(await tracker.SettingsAsync(cancellationToken).ConfigureAwait(false));
}
