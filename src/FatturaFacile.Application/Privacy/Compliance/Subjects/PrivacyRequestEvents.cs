// <copyright file="PrivacyRequestEvents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// Appends the steps of a data subject request to its history.
/// </summary>
/// <param name="events">The event repository.</param>
public sealed class PrivacyRequestEvents(IRepository<PrivacyDsrEvent> events)
{
    /// <summary>
    /// The event of a produced export.
    /// </summary>
    public const string Exported = "exported";

    /// <summary>
    /// Adds an event to the history of a request; the caller saves it.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="name">The event name.</param>
    /// <param name="fromStatus">The status before.</param>
    /// <param name="toStatus">The status after.</param>
    /// <param name="actorId">The acting user.</param>
    /// <param name="note">The note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is added.</returns>
    public Task RecordAsync(PrivacyDataSubjectRequest request, string name, string? fromStatus, string? toStatus, Guid? actorId, string? note, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var step = new PrivacyDsrEvent(request.Id, name);
        step.Describe(fromStatus, toStatus, actorId, note);
        return events.AddAsync(step, cancellationToken);
    }

    /// <summary>
    /// Determines whether the export of a request was produced.
    /// </summary>
    /// <param name="requestId">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when an "exported" event exists.</returns>
    public Task<bool> WasExportedAsync(Guid requestId, CancellationToken cancellationToken) =>
        events.AnyAsync(e => e.RequestId == requestId && e.Event == Exported, cancellationToken);
}
