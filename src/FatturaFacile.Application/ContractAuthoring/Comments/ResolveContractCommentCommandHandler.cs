// <copyright file="ResolveContractCommentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Comments;

/// <summary>
/// Handles <see cref="ResolveContractCommentCommand"/>: a comment that is resolved already cannot be resolved again.
/// </summary>
/// <param name="comments">The comments.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResolveContractCommentCommandHandler(
    IRepository<ContractComment> comments,
    ICurrentUserService currentUser,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<ResolveContractCommentCommand, ContractCommentDto>
{
    /// <inheritdoc/>
    public Task<ContractCommentDto> Handle(ResolveContractCommentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractCommentDto> HandleCoreAsync(ResolveContractCommentCommand command, CancellationToken cancellationToken)
    {
        var comment = await comments.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ContractAuthoringErrors.CommentNotFound();
        if (comment.IsResolved)
        {
            throw ContractAuthoringErrors.CommentResolved();
        }

        comment.Resolve(currentUser.UserId, await calendar.NowAsync(cancellationToken).ConfigureAwait(false));
        comments.Update(comment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractAuthoringPresenter.PresentComment(comment);
    }
}
