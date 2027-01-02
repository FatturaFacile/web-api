// <copyright file="PreviewCrmQuoteConfigurationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Handles <see cref="PreviewCrmQuoteConfigurationQuery"/>.</summary>
/// <param name="pricing">The pricing.</param>
public sealed class PreviewCrmQuoteConfigurationQueryHandler(
    CrmQuotePricing pricing)
    : IRequestHandler<PreviewCrmQuoteConfigurationQuery, CrmQuotePreviewDto>
{
    /// <inheritdoc/>
    public Task<CrmQuotePreviewDto> Handle(PreviewCrmQuoteConfigurationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return pricing.PriceAsync(request.Input, cancellationToken);
    }
}
