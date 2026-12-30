// <copyright file="QuoteTaxQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="QuoteTaxQuery"/>.
/// </summary>
/// <param name="profiles">The tax profile reader.</param>
public sealed class QuoteTaxQueryHandler(
    TaxProfiles profiles)
    : IRequestHandler<QuoteTaxQuery, TaxQuoteDto>
{
    /// <inheritdoc/>
    public Task<TaxQuoteDto> Handle(QuoteTaxQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxQuoteDto> HandleCoreAsync(QuoteTaxQuery request, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetAsync(request.Country!, cancellationToken).ConfigureAwait(false);
        return AgriculturalVat.Quote(profile, request.ProductKind!, request.NetAmount!.Value, request.SaleChannel ?? "direct");
    }
}
