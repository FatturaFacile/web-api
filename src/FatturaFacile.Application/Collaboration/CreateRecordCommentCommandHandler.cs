// <copyright file="CreateRecordCommentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="CreateRecordCommentCommand"/>.</summary>
/// <param name="records">The record types.</param>
/// <param name="members">The members.</param>
/// <param name="comments">The comments.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="notifier">The notifier.</param>
/// <param name="presenter">The presenter.</param>
public sealed class CreateRecordCommentCommandHandler(CollaborationRecords records, CollaborationMembers members, IRepository<CollabComment> comments, IUnitOfWork unitOfWork, ICollaborationMentionNotifier notifier, CollabCommentPresenter presenter)
    : IRequestHandler<CreateRecordCommentCommand, CollabCommentDto>
{
    /// <inheritdoc/>
    public Task<CollabCommentDto> Handle(CreateRecordCommentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CollabCommentDto> HandleCoreAsync(CreateRecordCommentCommand request, CancellationToken cancellationToken)
    {
        var (source, record) = await records.RequireAsync(request.RecordType, request.RecordId, cancellationToken).ConfigureAwait(false);
        var author = members.CurrentUserId();
        var requested = request.Input.Mentions ?? [];
        if (!await members.AreMembersAsync(requested, cancellationToken).ConfigureAwait(false))
        {
            throw CollaborationErrors.UnknownMention();
        }

        var comment = new CollabComment
        {
            CommentableType = source.Key,
            CommentableId = record.Id,
            UserId = author,
            Body = request.Input.Body!.Trim(),
            MentionedUserIds = [.. requested.Where(id => id != author)],
        };
        await comments.AddAsync(comment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (comment.MentionedUserIds.Count > 0)
        {
            var notice = new CollaborationMentionNotice(comment.Id, [.. comment.MentionedUserIds], source.Key, record.Id, record.Title, record.Path, author, comment.Body);
            await notifier.NotifyAsync(notice, cancellationToken).ConfigureAwait(false);
        }

        return (await presenter.PresentAsync([comment], cancellationToken).ConfigureAwait(false))[0];
    }
}
