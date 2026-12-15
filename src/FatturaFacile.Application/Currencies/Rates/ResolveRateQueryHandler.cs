// <copyright file="ResolveRateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Settings;
using MediatR;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>Resolves a rate.</summary>
/// <param name="selector">The selector.</param>
public sealed class ResolveRateQueryHandler(RateSelector selector) : IRequestHandler<ResolveRateQuery, ResolvedRateDto>
{
    /// <inheritdoc/>
    public Task<ResolvedRateDto> Handle(ResolveRateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        _ = IsoDate.TryParse(request.Date, out var date);
        return selector.SelectAsync(
            request.Base!.ToUpperInvariant(),
            request.Quote!.ToUpperInvariant(),
            date,
            request.RateType ?? ExchangeRateTypes.Mid,
            string.IsNullOrWhiteSpace(request.ContractReference) ? null : request.ContractReference.Trim(),
            cancellationToken);
    }
}
