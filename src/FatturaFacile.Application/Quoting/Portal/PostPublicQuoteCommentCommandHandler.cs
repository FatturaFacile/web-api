// <copyright file="PostPublicQuoteCommentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Handles <see cref="PostPublicQuoteCommentCommand"/> (Laravel "PostQuoteCommentHandler"): the comment is stored on the proposal
/// and the audit trail records it.
/// </summary>
/// <param name="gate">The door of the portal.</param>
/// <param name="comments">The comments.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PostPublicQuoteCommentCommandHandler(
    PublicQuoteGate gate,
    IRepository<CpqComment> comments,
    QuoteAuditTrail audit,
    IUnitOfWork unitOfWork) : IRequestHandler<PostPublicQuoteCommentCommand, PublicCommentCreatedDto>
{
    /// <summary>The author type of a comment of the customer.</summary>
    public const string CustomerAuthor = "customer";

    /// <inheritdoc/>
    public Task<PublicCommentCreatedDto> Handle(PostPublicQuoteCommentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PublicCommentCreatedDto> HandleCoreAsync(PostPublicQuoteCommentCommand command, CancellationToken cancellationToken)
    {
        var quote = await gate.ResolveAsync(command.Token, command.Session, allowClosed: false, cancellationToken).ConfigureAwait(false);
        var comment = new CpqComment(quote.Id, CustomerAuthor, command.Body!);
        comment.AssignTenant(quote.TenantId);
        comment.SetContext(command.AuthorName, command.LineId);
        await comments.AddAsync(comment, cancellationToken).ConfigureAwait(false);
        _ = await audit.RecordAsync(quote, "comment_posted", command.AuthorName ?? CustomerAuthor, command.IpAddress, new Dictionary<string, object?>(StringComparer.Ordinal) { ["comment_id"] = comment.Id }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PublicCommentCreatedDto(comment.Id);
    }
}
