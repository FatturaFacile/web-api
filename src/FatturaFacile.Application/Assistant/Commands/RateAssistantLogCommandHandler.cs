// <copyright file="RateAssistantLogCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Assistant.Dtos;
using FatturaFacile.Domain.Assistant;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Assistant.Commands;

/// <summary>
/// Handles <see cref="RateAssistantLogCommand"/>.
/// </summary>
/// <param name="logs">The question log repository.</param>
/// <param name="currentUser">The current user service.</param>
/// <param name="clock">The date/time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RateAssistantLogCommandHandler(
    IRepository<AssistantQuestionLog> logs,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RateAssistantLogCommand, AssistantLogDto>
{
    /// <inheritdoc/>
    public Task<AssistantLogDto> Handle(RateAssistantLogCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssistantLogDto> HandleCoreAsync(RateAssistantLogCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException("User is not authenticated.");
        var log = await logs.GetByIdAsync(request.LogId, cancellationToken).ConfigureAwait(false);
        if (log is not { IsDeleted: false } || log.UserId != userId)
        {
            throw AssistantErrors.LogNotFound();
        }

        log.Feedback = request.Rating;
        log.FeedbackComment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment;
        log.FeedbackAt = clock.UtcNow;

        logs.Update(log);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return AssistantPresenter.PresentLog(log);
    }
}
