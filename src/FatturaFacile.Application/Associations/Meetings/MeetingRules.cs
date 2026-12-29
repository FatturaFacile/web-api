// <copyright file="MeetingRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>The states of a meeting and the rules shared by its operations.</summary>
public static class MeetingRules
{
    /// <summary>A meeting being prepared.</summary>
    public const string Draft = "draft";

    /// <summary>A meeting whose notice has left.</summary>
    public const string Convened = "convened";

    /// <summary>A meeting in session.</summary>
    public const string Held = "held";

    /// <summary>A closed meeting.</summary>
    public const string Closed = "closed";

    /// <summary>A cancelled meeting.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Reads a meeting of the company.</summary>
    /// <param name="meetings">The meetings.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The meeting.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The meeting does not exist.</exception>
    public static Task<AssociationMeeting> RequireAsync(IRepository<AssociationMeeting> meetings, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(meetings);
        return RequireCoreAsync(meetings, id, cancellationToken);
    }

    /// <summary>Tells whether a status is one of those given.</summary>
    /// <param name="status">The status.</param>
    /// <param name="wanted">The accepted states.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsIn(string status, params string[] wanted) => wanted.Contains(status, StringComparer.Ordinal);

    private static async Task<AssociationMeeting> RequireCoreAsync(IRepository<AssociationMeeting> meetings, Guid id, CancellationToken cancellationToken)
    {
        return await meetings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Meeting not found.");
    }

    /// <summary>Refuses changes to a meeting that is neither a draft nor convened.</summary>
    /// <param name="meeting">The meeting.</param>
    /// <exception cref="Domain.Exceptions.ConflictException">The meeting is locked.</exception>
    public static void EnsureEditable(AssociationMeeting meeting)
    {
        ArgumentNullException.ThrowIfNull(meeting);
        if (!IsIn(meeting.Status, Draft, Convened))
        {
            throw Locked();
        }
    }

    /// <summary>The conflict of a locked meeting.</summary>
    /// <returns>The exception.</returns>
    public static Exception Locked() =>
        AssociationErrors.Conflict("association_governance.meeting_locked", "The meeting can no longer be changed.");
}
