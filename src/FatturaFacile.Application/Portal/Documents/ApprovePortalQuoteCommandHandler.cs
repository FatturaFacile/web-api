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
        if (quote is null || quote.ContactId != session.ContactId || string.Equals(quote.Status, QuoteStatus.Draft, StringComparison.Ordinal))
        {
            throw PortalErrors.ResourceNotFound("Quote not found.");
        }

        if (quote.SignedAt is not null || string.Equals(quote.Status, QuoteStatus.Accepted, StringComparison.Ordinal))
        {
            throw PortalErrors.QuoteAlreadyAccepted();
        }

        if (!QuoteStatus.Machine.Allows(quote.Status, QuoteStatus.Accepted))
        {
            throw PortalErrors.QuoteNotAcceptable();
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var signerName = request.SignerName.Trim();
        quote.Sign(signerName, request.SignatureData, now);

        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            var acceptanceNote = $"Customer Acceptance Note: {request.Notes.Trim()}";
            var combined = string.IsNullOrWhiteSpace(quote.Notes)
                ? acceptanceNote
                : $"{quote.Notes.Trim()}\n{acceptanceNote}";
            if (combined.Length > Quote.NotesMaxLength)
            {
                combined = combined[..Quote.NotesMaxLength];
            }

            quote.SetTexts(combined, quote.CustomText);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["quote_number"] = quote.QuoteNumber,
            ["signer_name"] = signerName,
            ["has_signature"] = !string.IsNullOrWhiteSpace(request.SignatureData),
        };

        _ = await tokenService.LogActivityAsync(
            session,
            "quote_approved",
            subjectType: "quote",
            subjectId: quote.Id,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            metadata: metadata,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return await PortalQuoteMapper.ToDtoAsync(quote, quoteItems, cancellationToken).ConfigureAwait(false);
    }
}
