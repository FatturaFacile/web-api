// <copyright file="IngestTerminalEventsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Handles <see cref="IngestTerminalEventsCommand"/>. A refused swipe (unknown badge, closed day, a clock out without a shift) never stops the
/// others and a retried swipe comes back as a duplicate.
/// </summary>
/// <param name="terminals">The terminals.</param>
public sealed class IngestTerminalEventsCommandHandler(AttendanceTerminals terminals) : IRequestHandler<IngestTerminalEventsCommand, AttTerminalBatchDto>
{
    /// <inheritdoc/>
    public Task<AttTerminalBatchDto> Handle(IngestTerminalEventsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttTerminalBatchDto> HandleCoreAsync(IngestTerminalEventsCommand request, CancellationToken cancellationToken)
    {
        var site = await terminals.AuthenticateAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var outcomes = await terminals.SwipeAsync(site, AttChannels.Terminal, request.Events, cancellationToken).ConfigureAwait(false);
        var results = outcomes.Select(o => o.Result).ToList();
        return new AttTerminalBatchDto
        {
            Results = results,
            Accepted = results.Count(r => string.Equals(r.Status, AttendanceTerminals.Accepted, StringComparison.Ordinal)),
            Duplicates = results.Count(r => string.Equals(r.Status, AttendanceTerminals.Duplicate, StringComparison.Ordinal)),
            Rejected = results.Count(r => string.Equals(r.Status, AttendanceTerminals.Rejected, StringComparison.Ordinal)),
        };
    }
}
