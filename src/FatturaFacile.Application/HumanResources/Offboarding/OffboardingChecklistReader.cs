// <copyright file="OffboardingChecklistReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Shows offboarding checklists with their tasks and the employee who leaves.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="employees">The employees.</param>
public sealed class OffboardingChecklistReader(IRepository<OnboardingTask> tasks, OffboardingEmployees employees)
{
    /// <summary>Shows checklists.</summary>
    /// <param name="checklists">The checklists.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The checklists as the API shows them, in the order given.</returns>
    public Task<IReadOnlyList<OffboardingChecklistDto>> ViewAsync(IReadOnlyList<OnboardingChecklist> checklists, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(checklists);
        return ViewCoreAsync(checklists, cancellationToken);
    }

    private async Task<IReadOnlyList<OffboardingChecklistDto>> ViewCoreAsync(IReadOnlyList<OnboardingChecklist> checklists, CancellationToken cancellationToken)
    {
        var ids = checklists.Select(x => x.Id).ToList();
        var found = ids.Count == 0 ? [] : await tasks.ListAsync(x => ids.Contains(x.OnboardingChecklistId), cancellationToken).ConfigureAwait(false);
        var byChecklist = found.OrderBy(x => x.SortOrder).ThenBy(x => x.Id).ToLookup(x => x.OnboardingChecklistId);
        var people = await employees.ByIdAsync(checklists.Select(x => x.EmployeeId), cancellationToken).ConfigureAwait(false);
        return [.. checklists.Select(x => OffboardingViews.ChecklistOf(x, byChecklist[x.Id], people.GetValueOrDefault(x.EmployeeId)))];
    }
}
