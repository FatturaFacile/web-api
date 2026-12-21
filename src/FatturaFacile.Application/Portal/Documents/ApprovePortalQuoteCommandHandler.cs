// <copyright file="ApprovePortalQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="ApprovePortalQuoteCommand"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="quotes">The quote repository.</param>
/// <param name="quoteItems">The quote line repository.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApprovePortalQuoteCommandHandler(
    PortalTokenService tokenService,
    IRepository<Quote> quotes,
    IRepository<QuoteItem> quoteItems,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApprovePortalQuoteCommand, PortalQuoteDto>
{
    /// <inheritdoc/>
    public Task<PortalQuoteDto> Handle(ApprovePortalQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalQuoteDto> HandleCoreAsync(ApprovePortalQuoteCommand request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);
        var quote = await quotes.GetByIdAsync(request.QuoteId, cancellationToken).ConfigureAwait(false);
        return quote is null || quote.ContactId != session.ContactId || string.Equals(quote.Status, QuoteStatus.Draft, StringComparison.Ordinal)
            ? throw PortalErrors.ResourceNotFound("Quote not found.")
            : await PortalQuoteWorkflow.ApproveAsync(
                session,
                quote,
                new PortalQuoteWorkflow.ApprovalInput(
                    request.SignerName,
                    request.SignatureData,
                    request.Notes,
                    new PortalClientInfo(request.IpAddress, request.UserAgent)),
                new PortalQuoteWorkflow.WorkflowDependencies(quoteItems, tokenService, timeProvider, unitOfWork),
                cancellationToken).ConfigureAwait(false);
    }
}
