// <copyright file="ListAssistantThreadsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Assistant.Dtos;
using FatturaFacile.Domain.Assistant;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Assistant.Queries;

/// <summary>
/// Handles <see cref="ListAssistantThreadsQuery"/>.
/// </summary>
/// <param name="threads">The thread repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="currentUser">The current user service.</param>
public sealed class ListAssistantThreadsQueryHandler(
    IRepository<AssistantThread> threads,
    IQueryExecutor executor,
    ICurrentUserService currentUser) : IRequestHandler<ListAssistantThreadsQuery, IReadOnlyList<AssistantThreadDto>>
{
    private const int ThreadLimit = 50;

    /// <inheritdoc/>
    public Task<IReadOnlyList<AssistantThreadDto>> Handle(ListAssistantThreadsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<AssistantThreadDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException("User is not authenticated.");
        var query = threads.Query()
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.LastMessageAt)
            .ThenByDescending(t => t.Id)
            .Take(ThreadLimit);

        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(t => AssistantPresenter.PresentThread(t))];
    }
}
