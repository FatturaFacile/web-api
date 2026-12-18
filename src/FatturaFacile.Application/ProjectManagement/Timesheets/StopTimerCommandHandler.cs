// <copyright file="StopTimerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="StopTimerCommand"/>.</summary>
/// <param name="book">The shared rules.</param>
public sealed class StopTimerCommandHandler(TimerBook book) : IRequestHandler<StopTimerCommand, TimerStoppedDto>
{
    /// <inheritdoc/>
    public Task<TimerStoppedDto> Handle(StopTimerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimerStoppedDto> HandleCoreAsync(StopTimerCommand request, CancellationToken cancellationToken)
    {
        var timer = await book.RequireAsync(cancellationToken).ConfigureAwait(false);
        var entry = await book.LogAsync(timer, request.Description.Value, cancellationToken).ConfigureAwait(false);
        return new TimerStoppedDto { Entry = entry };
    }
}
