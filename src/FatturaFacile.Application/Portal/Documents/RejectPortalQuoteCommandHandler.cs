// <copyright file="RejectPortalQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="RejectPortalQuoteCommand"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="quotes">The quote repository.</param>
/// <param name="quoteItems">The quote line repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectPortalQuoteCommandHandler(
    PortalTokenService tokenService,
    IRepository<Quote> quotes,
    IRepository<QuoteItem> quoteItems,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RejectPortalQuoteCommand, PortalQuoteDto>
{
    /// <inheritdoc/>
    public Task<PortalQuoteDto> Handle(RejectPortalQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalQuoteDto> HandleCoreAsync(RejectPortalQuoteCommand request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);
        var quote = await quotes.GetByIdAsync(request.QuoteId, cancellationToken).ConfigureAwait(false);
        if (quote is null || quote.ContactId != session.ContactId || string.Equals(quote.Status, QuoteStatus.Draft, StringComparison.Ordinal))
        {
            throw PortalErrors.ResourceNotFound("Quote not found.");
        }

        if (string.Equals(quote.Status, QuoteStatus.Accepted, StringComparison.Ordinal))
        {
            throw PortalErrors.QuoteAcceptedCannotReject();
        }

        if (!QuoteStatus.Machine.Allows(quote.Status, QuoteStatus.Rejected))
        {
            throw PortalErrors.QuoteNotRejectable();
        }

        var trimmedReason = request.Reason?.Trim();
        quote.Reject(trimmedReason);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["quote_number"] = quote.QuoteNumber,
            ["reason"] = trimmedReason,
        };

        _ = await tokenService.LogActivityAsync(
            session,
            "quote_rejected",
            subjectType: "quote",
            subjectId: quote.Id,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            metadata: metadata,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return await PortalQuoteMapper.ToDtoAsync(quote, quoteItems, cancellationToken).ConfigureAwait(false);
    }
}
