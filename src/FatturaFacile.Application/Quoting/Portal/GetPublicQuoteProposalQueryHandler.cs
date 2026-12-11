// <copyright file="GetPublicQuoteProposalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Handles <see cref="GetPublicQuoteProposalQuery"/> (Laravel "GetPublicQuoteProposalHandler"): the first time the customer opens a
/// sent proposal it becomes "viewed" and the audit trail records it; the view carries the choices already made, the comments and
/// whether the signed proposal can be downloaded.
/// </summary>
/// <param name="gate">The door of the portal.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="comments">The comments.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetPublicQuoteProposalQueryHandler(
    PublicQuoteGate gate,
    IRepository<CpqQuote> quotes,
    IRepository<CpqComment> comments,
    QuoteAuditTrail audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<GetPublicQuoteProposalQuery, PublicProposalDto>
{
    /// <inheritdoc/>
    public Task<PublicProposalDto> Handle(GetPublicQuoteProposalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PublicProposalDto> HandleCoreAsync(GetPublicQuoteProposalQuery request, CancellationToken cancellationToken)
    {
        var quote = await gate.ResolveAsync(request.Token, request.Session, allowClosed: true, cancellationToken).ConfigureAwait(false);
        if (string.Equals(quote.Status, CpqQuoteStatuses.Sent, StringComparison.Ordinal))
        {
            quote.MarkViewed(clock.UtcNow);
            quotes.Update(quote);
            _ = await audit.RecordAsync(quote, "viewed", "customer", request.IpAddress, payload: null, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        var notes = await comments.ListAsync(c => c.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        return PublicQuoteViewBuilder.Build(quote, QuoteJson.ReadSelections(quote.CustomerSelections)) with
        {
            HasSignedDocument = quote.SignedDocumentPath is not null,
            Comments = [.. notes.OrderBy(c => c.CreatedAt).Select(c => new PublicProposalCommentDto(c.AuthorType, c.AuthorName, c.Body, c.CreatedAt))],
        };
    }
}
