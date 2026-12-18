// <copyright file="ResumeTimerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="ResumeTimerCommand"/>.</summary>
/// <param name="book">The shared rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResumeTimerCommandHandler(TimerBook book, IUnitOfWork unitOfWork) : IRequestHandler<ResumeTimerCommand, TimerDto>
{
    /// <inheritdoc/>
    public async Task<TimerDto> Handle(ResumeTimerCommand request, CancellationToken cancellationToken)
    {
        var timer = await book.RequireAsync(cancellationToken).ConfigureAwait(false);
        if (!timer.IsPaused)
        {
            throw TimesheetErrors.NotPaused();
        }

        timer.StartedAt = book.Now;
        timer.IsPaused = false;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(timer, cancellationToken).ConfigureAwait(false);
    }
}
