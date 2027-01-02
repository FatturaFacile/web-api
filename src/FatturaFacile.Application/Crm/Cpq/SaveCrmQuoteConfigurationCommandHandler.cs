// <copyright file="SaveCrmQuoteConfigurationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Handles <see cref="SaveCrmQuoteConfigurationCommand"/>.</summary>
/// <param name="quotes">The quotes.</param>
/// <param name="partners">The partners.</param>
/// <param name="opportunities">The opportunities.</param>
/// <param name="pricing">The pricing.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmQuoteConfigurationCommandHandler(
    IRepository<CrmQuoteConfiguration> quotes,
    IRepository<CrmPartner> partners,
    IRepository<CrmOpportunity> opportunities,
    CrmQuotePricing pricing,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmQuoteConfigurationCommand, CrmQuoteConfigurationDto>
{
    /// <inheritdoc/>
    public Task<CrmQuoteConfigurationDto> Handle(SaveCrmQuoteConfigurationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmQuoteConfigurationDto> HandleCoreAsync(SaveCrmQuoteConfigurationCommand request, CancellationToken cancellationToken)
    {
        var quote = request.Id is { } id
            ? await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CrmQuoteConfiguration), id)
            : new CrmQuoteConfiguration();
        CrmQuoteRules.EnsureEditable(quote);
        if (request.OpportunityId is { } opportunity && !await opportunities.AnyAsync(o => o.Id == opportunity, cancellationToken).ConfigureAwait(false))
        {
            throw CrmReferences.Unknown("opportunity_id");
        }

        if (request.PartnerId is { } partner && !await partners.AnyAsync(p => p.Id == partner, cancellationToken).ConfigureAwait(false))
        {
            throw CrmReferences.Unknown("partner_id");
        }

        quote.Name = request.Name ?? quote.Name;
        quote.OpportunityId = request.OpportunityId ?? quote.OpportunityId;
        quote.ProductConfigurationId = request.ProductConfigurationId ?? quote.ProductConfigurationId;
        quote.PartnerId = request.PartnerId ?? quote.PartnerId;
        var stored = request.Id is null ? null : CrmQuoteInput.Of(quote);
        var input = new CrmQuoteInput(
            quote.ProductConfigurationId,
            quote.PartnerId,
            request.Quantity ?? stored?.Quantity,
            request.UnitPrice ?? stored?.UnitPrice,
            request.Currency?.ToUpperInvariant() ?? stored?.Currency,
            request.ExtraDiscountPercent ?? stored?.ExtraDiscountPercent);
        CrmQuoteRules.Apply(quote, await pricing.PriceAsync(input, cancellationToken).ConfigureAwait(false));
        quote.Status = CrmQuoteStatuses.Draft;
        if (request.Id is null)
        {
            await quotes.AddAsync(quote, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            quotes.Update(quote);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmQuoteConfigurationDto.From(quote);
    }
}
