// <copyright file="KioskClockCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="KioskClockCommand"/>: a refused swipe is a 422 with the code of the refusal.</summary>
/// <param name="terminals">The terminals.</param>
public sealed class KioskClockCommandHandler(AttendanceTerminals terminals) : IRequestHandler<KioskClockCommand, AttTerminalResultDto>
{
    /// <inheritdoc/>
    public Task<AttTerminalResultDto> Handle(KioskClockCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttTerminalResultDto> HandleCoreAsync(KioskClockCommand request, CancellationToken cancellationToken)
    {
        var site = await terminals.AuthenticateAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var outcome = (await terminals.SwipeAsync(site, AttChannels.Kiosk, [request.Swipe], cancellationToken).ConfigureAwait(false))[0];
        return string.Equals(outcome.Result.Status, AttendanceTerminals.Rejected, StringComparison.Ordinal)
            ? throw new FieldRuleViolationException(outcome.Result.Code!, "badge_identifier", outcome.Message ?? outcome.Result.Code!)
            : outcome.Result;
    }
}
