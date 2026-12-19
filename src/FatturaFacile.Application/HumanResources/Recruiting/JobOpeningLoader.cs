// <copyright file="JobOpeningLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Builds the views of job openings with the position, the department and the number of applications.</summary>
/// <param name="positions">The positions.</param>
/// <param name="departments">The departments.</param>
/// <param name="applications">The candidate applications.</param>
public sealed class JobOpeningLoader(IRepository<Position> positions, IRepository<Department> departments, IRepository<CandidateApplication> applications)
{
    /// <summary>Shows openings.</summary>
    /// <param name="openings">The openings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the order of the openings.</returns>
    public Task<IReadOnlyList<JobOpeningDto>> ViewAsync(IReadOnlyCollection<JobOpening> openings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(openings);
        return ViewCoreAsync(openings, cancellationToken);
    }

    private async Task<IReadOnlyList<JobOpeningDto>> ViewCoreAsync(IReadOnlyCollection<JobOpening> openings, CancellationToken cancellationToken)
    {
        if (openings.Count == 0)
        {
            return [];
        }

        var positionIds = openings.Select(x => x.PositionId).Distinct().ToList();
        var departmentIds = openings.Where(x => x.DepartmentId != null).Select(x => x.DepartmentId).Distinct().ToList();
        var openingIds = openings.Select(x => x.Id).ToList();
        var positionTitles = (await positions.ListAsync(x => positionIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.Title);
        var departmentNames = (await departments.ListAsync(x => departmentIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.Name);
        var counts = (await applications.ListAsync(x => openingIds.Contains(x.JobOpeningId), cancellationToken).ConfigureAwait(false))
            .GroupBy(x => x.JobOpeningId)
            .ToDictionary(x => x.Key, x => x.Count());
        return
        [
            .. openings.Select(x => JobOpeningViews.OpeningOf(
                x,
                positionTitles.GetValueOrDefault(x.PositionId),
                x.DepartmentId is { } department ? departmentNames.GetValueOrDefault(department) : null,
                counts.GetValueOrDefault(x.Id))),
        ];
    }
}
