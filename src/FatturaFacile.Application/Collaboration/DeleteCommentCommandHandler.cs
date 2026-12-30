// <copyright file="DeleteCommentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="DeleteCommentCommand"/>.</summary>
/// <param name="members">The members.</param>
/// <param name="comments">The comments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCommentCommandHandler(CollaborationMembers members, IRepository<CollabComment> comments, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCommentCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteCommentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteCommentCommand request, CancellationToken cancellationToken)
    {
        var comment = await comments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (comment is not { IsDeleted: false })
        {
            throw CollaborationErrors.CommentNotFound();
        }

        if (comment.UserId != members.CurrentUserId() && !await members.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw CollaborationErrors.CommentNotDeletable();
        }

        comments.Remove(comment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
