// <copyright file="CandidateStages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Moves candidate applications between the columns of the recruiting board and keeps their history.</summary>
/// <param name="applications">The candidate applications.</param>
/// <param name="events">The stage history.</param>
/// <param name="currentUser">The signed in user.</param>
/// <param name="clock">The clock.</param>
public sealed class CandidateStages(IRepository<CandidateApplication> applications, IRepository<CandidateStageEvent> events, ICurrentUserService currentUser, TimeProvider clock)
{
    /// <summary>Gets the position after the last card of a column.</summary>
    /// <param name="openingId">The job opening.</param>
    /// <param name="stage">The column.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The next position, starting at 0.</returns>
    public async Task<int> NextPositionAsync(Guid openingId, string stage, CancellationToken cancellationToken)
    {
        var column = await applications.ListAsync(x => x.JobOpeningId == openingId && x.Stage == stage, cancellationToken).ConfigureAwait(false);
        return column.Count == 0 ? 0 : column.Max(x => x.BoardPosition) + 1;
    }

    /// <summary>Records the first entry of a new application in the history.</summary>
    /// <param name="application">The application.</param>
    /// <param name="note">The note, or null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task OpenAsync(CandidateApplication application, string? note, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(application);
        return RecordAsync(application, from: null, note, cancellationToken);
    }

    /// <summary>Puts an application at the end of another column and records the move.</summary>
    /// <param name="application">The application.</param>
    /// <param name="stage">The stage reached.</param>
    /// <param name="note">The note, or null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EnterAsync(CandidateApplication application, string stage, string? note, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(application);
        ArgumentNullException.ThrowIfNull(stage);
        return EnterCoreAsync(application, stage, note, cancellationToken);
    }

    /// <summary>Places an application at a position of its column and renumbers the other cards.</summary>
    /// <param name="application">The application.</param>
    /// <param name="position">The position asked for; it is kept inside the column.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task PlaceAsync(CandidateApplication application, int position, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(application);
        return PlaceCoreAsync(application, position, cancellationToken);
    }

    private async Task EnterCoreAsync(CandidateApplication application, string stage, string? note, CancellationToken cancellationToken)
    {
        var from = application.Stage;
        application.BoardPosition = await NextPositionAsync(application.JobOpeningId, stage, cancellationToken).ConfigureAwait(false);
        application.Stage = stage;
        application.StageEnteredAt = clock.GetUtcNow().UtcDateTime;
        applications.Update(application);
        await RecordAsync(application, from, note, cancellationToken).ConfigureAwait(false);
    }

    private Task RecordAsync(CandidateApplication application, string? from, string? note, CancellationToken cancellationToken) =>
        events.AddAsync(
            new CandidateStageEvent
            {
                CandidateApplicationId = application.Id,
                FromStage = from,
                ToStage = application.Stage,
                ActorUserId = currentUser.UserId,
                Note = note,
            },
            cancellationToken);

    private async Task PlaceCoreAsync(CandidateApplication application, int position, CancellationToken cancellationToken)
    {
        var column = (await applications.ListAsync(x => x.JobOpeningId == application.JobOpeningId && x.Stage == application.Stage && x.Id != application.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.BoardPosition)
            .ThenBy(x => x.CreatedAt)
            .ToList();
        var index = Math.Max(0, Math.Min(position, column.Count));
        column.Insert(index, application);
        for (var slot = 0; slot < column.Count; slot++)
        {
            if (column[slot].BoardPosition != slot)
            {
                column[slot].BoardPosition = slot;
                applications.Update(column[slot]);
            }
        }
    }
}
