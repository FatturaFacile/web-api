// <copyright file="ListProjectsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Handles <see cref="ListProjectsQuery"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="projects">The projects.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListProjectsQueryHandler(ProjectBook book, IRepository<PrjProject> projects, IGridQuery gridQuery)
    : IRequestHandler<ListProjectsQuery, GridResult<ProjectDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ProjectDto>> Handle(ListProjectsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<PrjProject> Select(IQueryable<PrjProject> query, ListProjectsQuery request)
    {
        if (request.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        if (request.ProjectType is { } type)
        {
            query = query.Where(x => x.ProjectType == type);
        }

        if (request.ContactId is { } contact)
        {
            query = query.Where(x => x.ContactId == contact);
        }

        if (request.ProjectManagerUserId is { } manager)
        {
            query = query.Where(x => x.ProjectManagerUserId == manager);
        }

        if (request.Search is { } search)
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(x => x.ProjectNumber.ToLower().Contains(term) || x.Name.ToLower().Contains(term));
        }

        return query;
    }

    private async Task<GridResult<ProjectDto>> HandleCoreAsync(ListProjectsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Select(projects.Query(), request).OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ProjectListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(book.Summarize);
    }
}
