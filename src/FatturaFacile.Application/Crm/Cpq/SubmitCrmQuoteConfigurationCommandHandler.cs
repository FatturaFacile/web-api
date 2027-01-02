// <copyright file="SubmitCrmQuoteConfigurationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Handles <see cref="SubmitCrmQuoteConfigurationCommand"/>.</summary>
/// <param name="quotes">The quotes.</param>
/// <param name="pricing">The pricing.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitCrmQuoteConfigurationCommandHandler(
    IRepository<CrmQuoteConfiguration> quotes,
    CrmQuotePricing pricing,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitCrmQuoteConfigurationCommand, CrmQuoteConfigurationDto>
{
    /// <inheritdoc/>
    public Task<CrmQuoteConfigurationDto> Handle(SubmitCrmQuoteConfigurationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmQuoteConfigurationDto> HandleCoreAsync(SubmitCrmQuoteConfigurationCommand request, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmQuoteConfiguration), request.Id);
        CrmQuoteRules.EnsureEditable(quote);
        CrmQuoteRules.Apply(quote, await pricing.PriceAsync(CrmQuoteInput.Of(quote), cancellationToken).ConfigureAwait(false));
        quote.Status = quote.RequiredApproverRole is null ? CrmQuoteStatuses.Approved : CrmQuoteStatuses.PendingApproval;
        quote.DecisionReason = null;
        quote.DecidedAt = null;
        quote.DecidedByUserId = null;
        quotes.Update(quote);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmQuoteConfigurationDto.From(quote);
    }
}
