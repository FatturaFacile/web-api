// <copyright file="GetAssistantThreadQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Assistant.Dtos;
using FatturaFacile.Domain.Assistant;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Assistant.Queries;

/// <summary>
/// Handles <see cref="GetAssistantThreadQuery"/>.
/// </summary>
/// <param name="threads">The thread repository.</param>
/// <param name="logs">The question log repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="currentUser">The current user service.</param>
public sealed class GetAssistantThreadQueryHandler(
    IRepository<AssistantThread> threads,
    IRepository<AssistantQuestionLog> logs,
    IQueryExecutor executor,
    ICurrentUserService currentUser) : IRequestHandler<GetAssistantThreadQuery, AssistantThreadDto>
{
    /// <inheritdoc/>
    public Task<AssistantThreadDto> Handle(GetAssistantThreadQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssistantThreadDto> HandleCoreAsync(GetAssistantThreadQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException("User is not authenticated.");
        var thread = await threads.GetByIdAsync(request.ThreadId, cancellationToken).ConfigureAwait(false);
        if (thread is not { IsDeleted: false } || thread.UserId != userId)
        {
            throw AssistantErrors.ThreadNotFound();
        }

        var messageQuery = logs.Query()
            .Where(l => l.ThreadId == thread.Id)
            .OrderBy(l => l.CreatedAt)
            .ThenBy(l => l.Id);

        var messages = await executor.ToListAsync(messageQuery, cancellationToken).ConfigureAwait(false);
        return AssistantPresenter.PresentThread(thread, messages);
    }
}
