// <copyright file="PauseTimerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="PauseTimerCommand"/>.</summary>
/// <param name="book">The shared rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PauseTimerCommandHandler(TimerBook book, IUnitOfWork unitOfWork) : IRequestHandler<PauseTimerCommand, TimerDto>
{
    /// <inheritdoc/>
    public async Task<TimerDto> Handle(PauseTimerCommand request, CancellationToken cancellationToken)
    {
        var timer = await book.RequireAsync(cancellationToken).ConfigureAwait(false);
        if (timer.IsPaused)
        {
            throw TimesheetErrors.AlreadyPaused();
        }

        timer.AccumulatedSeconds = timer.ElapsedSeconds(book.Now);
        timer.IsPaused = true;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(timer, cancellationToken).ConfigureAwait(false);
    }
}
