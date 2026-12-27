// <copyright file="BackgroundTaskFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PlatformScalability;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Finds the tasks of the current user; anyone else's task does not exist.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="currentUser">The user.</param>
public sealed class BackgroundTaskFinder(IRepository<BackgroundTask> tasks, ICurrentUserService currentUser)
{
    /// <summary>Gets a tracked task of the user.</summary>
    /// <param name="id">The task.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The owned task.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">No such task of this user.</exception>
    public async Task<BackgroundTask> OwnAsync(Guid id, CancellationToken cancellationToken)
    {
        var task = await tasks.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return task is not null && task.UserId == currentUser.UserId ? task : throw PlatformScaleErrors.TaskNotFound();
    }
}
