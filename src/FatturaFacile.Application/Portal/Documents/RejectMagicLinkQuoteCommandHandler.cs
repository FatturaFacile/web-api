// <copyright file="RejectMagicLinkQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="RejectMagicLinkQuoteCommand"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="quotes">The quote repository.</param>
/// <param name="quoteItems">The quote item repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectMagicLinkQuoteCommandHandler(
    PortalTokenService tokenService,
    IRepository<Quote> quotes,
    IRepository<QuoteItem> quoteItems,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RejectMagicLinkQuoteCommand, PortalQuoteDto>
{
    /// <inheritdoc/>
    public Task<PortalQuoteDto> Handle(RejectMagicLinkQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalQuoteDto> HandleCoreAsync(RejectMagicLinkQuoteCommand request, CancellationToken cancellationToken)
    {
        var accessToken = await tokenService.ResolveTokenAsync(request.Token, requiredType: null, cancellationToken).ConfigureAwait(false);
        var quote = await PortalQuoteWorkflow.ResolveMagicLinkQuoteAsync(accessToken, quotes, cancellationToken).ConfigureAwait(false);

        return await PortalQuoteWorkflow.RejectAsync(
            accessToken,
            quote,
            request.Reason,
            new PortalClientInfo(request.IpAddress, request.UserAgent),
            new PortalQuoteWorkflow.WorkflowDependencies(quoteItems, tokenService, TimeProvider.System, unitOfWork),
            cancellationToken).ConfigureAwait(false);
    }
}
