// <copyright file="ListTasksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Handles <see cref="ListTasksQuery"/>.</summary>
/// <param name="projects">The project book.</param>
/// <param name="book">The task book.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListTasksQueryHandler(ProjectBook projects, TaskBook book, IRepository<PrjTask> tasks, IGridQuery gridQuery)
    : IRequestHandler<ListTasksQuery, GridResult<TaskDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TaskDto>> Handle(ListTasksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TaskDto>> HandleCoreAsync(ListTasksQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var query = tasks.Query().Where(x => x.ProjectId == project.Id);
        if (request.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        var ordered = query.OrderBy(x => x.SortOrder).ThenBy(x => x.PlannedStartDate).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, TaskListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<PrjTask> found = result.IsValues ? [] : [.. result.Page!.Items];
        var described = (await book.DescribeAsync(found, cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);
        return result.Map(x => described[x.Id]);
    }
}
