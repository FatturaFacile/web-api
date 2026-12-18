// <copyright file="DiscardTimerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="DiscardTimerCommand"/>.</summary>
/// <param name="book">The shared rules.</param>
/// <param name="timers">The running timers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DiscardTimerCommandHandler(TimerBook book, IRepository<PrjActiveTimer> timers, IUnitOfWork unitOfWork)
    : IRequestHandler<DiscardTimerCommand, Unit>
{
    /// <inheritdoc/>
    public async Task<Unit> Handle(DiscardTimerCommand request, CancellationToken cancellationToken)
    {
        timers.Remove(await book.RequireAsync(cancellationToken).ConfigureAwait(false));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
