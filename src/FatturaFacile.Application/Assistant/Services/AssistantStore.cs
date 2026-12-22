// <copyright file="AssistantStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Assistant.Dtos;
using FatturaFacile.Domain.Assistant;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Assistant.Services;

/// <summary>
/// Persists assistant threads and question logs for <see cref="AssistantService"/>.
/// </summary>
/// <param name="threads">The thread repository.</param>
/// <param name="logs">The question log repository.</param>
/// <param name="memberships">The tenant membership repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The date/time provider.</param>
public sealed class AssistantStore(
    IRepository<AssistantThread> threads,
    IRepository<AssistantQuestionLog> logs,
    IRepository<TenantMembership> memberships,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Validates that a thread exists and belongs to the caller.
    /// </summary>
    /// <param name="userId">The caller user identifier.</param>
    /// <param name="threadId">The thread identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked thread, or <see langword="null"/> when <paramref name="threadId"/> is <see langword="null"/>.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The thread does not exist or belongs to another user.</exception>
    public async Task<AssistantThread?> RequireOwnThreadAsync(
        Guid userId,
        Guid? threadId,
        CancellationToken cancellationToken)
    {
        if (threadId is not { } tid)
        {
            return null;
        }

        var thread = await threads.GetByIdAsync(tid, cancellationToken).ConfigureAwait(false);
        return thread is not { IsDeleted: false } || thread.UserId != userId
            ? throw AssistantErrors.InvalidThreadId()
            : thread;
    }

    /// <summary>
    /// Records the question log in the existing or newly created thread and returns the answer DTO.
    /// </summary>
    /// <param name="record">The question outcome record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer DTO.</returns>
    public Task<AssistantAnswerDto> RecordAsync(
        AssistantRecordInput record,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return RecordCoreAsync(record, cancellationToken);
    }

    private async Task<AssistantAnswerDto> RecordCoreAsync(
        AssistantRecordInput record,
        CancellationToken cancellationToken)
    {

        var now = clock.UtcNow;
        var thread = record.ExistingThread;

        if (thread is null)
        {
            thread = new AssistantThread
            {
                UserId = record.UserId,
                Title = record.Question.Length <= 100 ? record.Question : record.Question[..100],
                LastMessageAt = now,
            };
            await threads.AddAsync(thread, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            thread.LastMessageAt = now;
            threads.Update(thread);
        }

        var role = await GetRoleAsync(record.UserId, record.TenantId, cancellationToken).ConfigureAwait(false);

        var log = new AssistantQuestionLog
        {
            ThreadId = thread.Id,
            UserId = record.UserId,
            Role = role,
            Question = record.Question,
            Resolver = record.ResolverName,
            QueryKey = record.Query?.Key,
            ParametersJson = JsonSerializer.Serialize(record.Parameters),
            Outcome = record.Outcome,
            RowCount = record.Rows.Count,
        };

        await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new AssistantAnswerDto
        {
            Outcome = record.Outcome,
            Query = record.Query?.Key,
            Description = record.Query?.Description,
            Parameters = record.Parameters,
            Rows = record.Rows,
            ThreadId = thread.Id,
            LogId = log.Id,
        };
    }

    private async Task<string?> GetRoleAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken)
    {
        var matches = await memberships.ListAsync(
            m => m.TenantId == tenantId && m.UserId == userId,
            cancellationToken).ConfigureAwait(false);
        return matches.FirstOrDefault()?.Role;
    }
}
