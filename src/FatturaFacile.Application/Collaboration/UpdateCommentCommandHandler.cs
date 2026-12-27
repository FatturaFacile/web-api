// <copyright file="UpdateCommentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="UpdateCommentCommand"/>.</summary>
/// <param name="records">The record types.</param>
/// <param name="members">The members.</param>
/// <param name="comments">The comments.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="notifier">The notifier.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
public sealed class UpdateCommentCommandHandler(CollaborationRecords records, CollaborationMembers members, IRepository<CollabComment> comments, IUnitOfWork unitOfWork, ICollaborationMentionNotifier notifier, CollabCommentPresenter presenter, IDateTimeProvider clock)
    : IRequestHandler<UpdateCommentCommand, CollabCommentDto>
{
    /// <inheritdoc/>
    public Task<CollabCommentDto> Handle(UpdateCommentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CollabCommentDto> HandleCoreAsync(UpdateCommentCommand request, CancellationToken cancellationToken)
    {
        var comment = await comments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (comment is not { IsDeleted: false })
        {
            throw CollaborationErrors.CommentNotFound();
        }

        var author = members.CurrentUserId();
        if (comment.UserId != author)
        {
            throw CollaborationErrors.CommentNotEditable();
        }

        var (source, record) = await records.RequireAsync(comment.CommentableType, comment.CommentableId, cancellationToken).ConfigureAwait(false);
        var requested = request.Input.Mentions ?? [];
        if (!await members.AreMembersAsync(requested, cancellationToken).ConfigureAwait(false))
        {
            throw CollaborationErrors.UnknownMention();
        }

        List<Guid> mentions = [.. requested.Where(id => id != author)];
        List<Guid> added = [.. mentions.Except(comment.MentionedUserIds)];
        comment.Body = request.Input.Body!.Trim();
        comment.MentionedUserIds = mentions;
        comment.EditedAt = clock.UtcNow;
        comments.Update(comment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (added.Count > 0)
        {
            var notice = new CollaborationMentionNotice(comment.Id, added, source.Key, record.Id, record.Title, record.Path, author, comment.Body);
            await notifier.NotifyAsync(notice, cancellationToken).ConfigureAwait(false);
        }

        return (await presenter.PresentAsync([comment], cancellationToken).ConfigureAwait(false))[0];
    }
}
