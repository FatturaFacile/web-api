// <copyright file="DeleteAssistantThreadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Assistant;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Assistant.Commands;

/// <summary>
/// Handles <see cref="DeleteAssistantThreadCommand"/>.
/// </summary>
/// <param name="threads">The thread repository.</param>
/// <param name="currentUser">The current user service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteAssistantThreadCommandHandler(
    IRepository<AssistantThread> threads,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteAssistantThreadCommand>
{
    /// <inheritdoc/>
    public Task Handle(DeleteAssistantThreadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DeleteAssistantThreadCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException("User is not authenticated.");
        var thread = await threads.GetByIdAsync(request.ThreadId, cancellationToken).ConfigureAwait(false);
        if (thread is not { IsDeleted: false } || thread.UserId != userId)
        {
            throw AssistantErrors.ThreadNotFound();
        }

        threads.Remove(thread);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
