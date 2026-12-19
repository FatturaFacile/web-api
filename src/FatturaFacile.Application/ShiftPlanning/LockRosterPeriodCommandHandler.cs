// <copyright file="LockRosterPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Handles <see cref="LockRosterPeriodCommand"/>.</summary>
/// <param name="periods">The roster periods.</param>
/// <param name="actors">The actors.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LockRosterPeriodCommandHandler(IRepository<RosterSchedulePeriod> periods, RosterActors actors, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<LockRosterPeriodCommand, RosterPeriodDto>
{
    /// <inheritdoc/>
    public Task<RosterPeriodDto> Handle(LockRosterPeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RosterPeriodDto> HandleCoreAsync(LockRosterPeriodCommand request, CancellationToken cancellationToken)
    {
        var userId = actors.RequireUserId();
        var period = await periods.GetByIdAsync(request.PeriodId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.PeriodNotFound();
        if (!string.Equals(period.Status, RosterStatuses.Published, StringComparison.Ordinal))
        {
            throw RosterErrors.PeriodNotPublished();
        }

        period.Status = RosterStatuses.Locked;
        period.LockedAt = clock.UtcNow;
        period.LockedBy = userId;
        periods.Update(period);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RosterViews.PeriodOf(period);
    }
}
