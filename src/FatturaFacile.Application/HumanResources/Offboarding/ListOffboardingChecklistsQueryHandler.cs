// <copyright file="ListOffboardingChecklistsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Handles <see cref="ListOffboardingChecklistsQuery"/>.</summary>
/// <param name="checklists">The checklists.</param>
/// <param name="reader">The checklist reader.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListOffboardingChecklistsQueryHandler(IRepository<OnboardingChecklist> checklists, OffboardingChecklistReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListOffboardingChecklistsQuery, GridResult<OffboardingChecklistDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<OffboardingChecklistDto>> Handle(ListOffboardingChecklistsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OffboardingChecklistDto>> HandleCoreAsync(ListOffboardingChecklistsQuery request, CancellationToken cancellationToken)
    {
        var query = checklists.Query().Where(x => x.Kind == OnboardingKinds.Offboarding);
        if (request.EmployeeId is { } employeeId)
        {
            query = query.Where(x => x.EmployeeId == employeeId);
        }

        if (string.Equals(request.Status, "open", StringComparison.Ordinal))
        {
            query = query.Where(x => x.CompletedAt == null);
        }
        else if (string.Equals(request.Status, "completed", StringComparison.Ordinal))
        {
            query = query.Where(x => x.CompletedAt != null);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id), OffboardingListing.Checklists, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var shown = (await reader.ViewAsync(result.Page?.Items ?? [], cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => shown[x.Id]);
    }
}
