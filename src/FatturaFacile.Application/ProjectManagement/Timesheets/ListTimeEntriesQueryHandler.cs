// <copyright file="ListTimeEntriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="ListTimeEntriesQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="entries">The time entries.</param>
/// <param name="gridQuery">The grid runner.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTimeEntriesQueryHandler(ProjectBook projects, IRepository<PrjTimeEntry> entries, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListTimeEntriesQuery, GridResult<TimeEntryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TimeEntryDto>> Handle(ListTimeEntriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly? Day(string? value) =>
        string.IsNullOrEmpty(value) ? null : DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<GridResult<TimeEntryDto>> HandleCoreAsync(ListTimeEntriesQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);

        // Empty grid rows are kept as cells without hours; they are not logged time.
        var query = entries.Query().Where(e => e.ProjectId == project.Id && e.HoursWorked > 0m);
        if (request.Status is { } status)
        {
            query = query.Where(e => e.Status == status);
        }

        if (request.UserId is { } person)
        {
            query = query.Where(e => e.UserId == person);
        }

        if (Day(request.From) is { } from)
        {
            query = query.Where(e => e.WorkDate >= from);
        }

        if (Day(request.To) is { } to)
        {
            query = query.Where(e => e.WorkDate <= to);
        }

        var ordered = query.OrderByDescending(e => e.WorkDate).ThenByDescending(e => e.Id);
        var result = await gridQuery.ExecuteAsync(ordered, TimeEntryListing.Entries, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<TimeEntryDto>);
    }
}
