// <copyright file="RecruitingVacancy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Works out how many seats of a budgeted position are still vacant.</summary>
/// <param name="positions">The positions.</param>
/// <param name="employees">The employees.</param>
/// <param name="openings">The job openings.</param>
public sealed class RecruitingVacancy(IRepository<Position> positions, IRepository<Employee> employees, IRepository<JobOpening> openings)
{
    /// <summary>Gets the vacant seats of a position: the budget less the employees who have not left and the seats other open openings reserve.</summary>
    /// <param name="positionId">The position.</param>
    /// <param name="excludingOpening">The opening that is being changed, which does not reserve seats against itself.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The vacant seats, never below zero.</returns>
    public Task<int> AvailableAsync(Guid positionId, Guid? excludingOpening, CancellationToken cancellationToken) =>
        AvailableCoreAsync(positionId, excludingOpening, cancellationToken);

    private async Task<int> AvailableCoreAsync(Guid positionId, Guid? excludingOpening, CancellationToken cancellationToken)
    {
        var position = await positions.GetByIdAsync(positionId, cancellationToken).ConfigureAwait(false);
        if (position is null)
        {
            return 0;
        }

        var incumbents = await employees.CountAsync(x => x.PositionId == positionId && x.EmploymentStatus != EmploymentStatuses.Terminated, cancellationToken).ConfigureAwait(false);
        var reserved = (await openings.ListAsync(x => x.PositionId == positionId && JobOpeningStatuses.Open.Contains(x.Status) && x.Id != excludingOpening, cancellationToken).ConfigureAwait(false))
            .Sum(JobOpeningTexts.Remaining);
        return Math.Max(0, position.HeadcountBudget - incumbents - reserved);
    }
}
