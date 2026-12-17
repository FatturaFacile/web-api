// <copyright file="ListProjectAuditTrailQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Handles <see cref="ListProjectAuditTrailQuery"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="entries">The audit entries.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListProjectAuditTrailQueryHandler(ProjectBook book, IRepository<PrjAuditEntry> entries, IGridQuery gridQuery)
    : IRequestHandler<ListProjectAuditTrailQuery, GridResult<ProjectAuditEntryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ProjectAuditEntryDto>> Handle(ListProjectAuditTrailQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static JsonElement? Parse(string? json) => json is null ? null : JsonSerializer.Deserialize<JsonElement>(json);

    private static ProjectAuditEntryDto Describe(PrjAuditEntry entry) => new()
    {
        Id = entry.Id,
        ActorUserId = entry.ActorUserId,
        EventType = entry.EventType,
        Description = entry.Description,
        BeforeState = Parse(entry.BeforeState),
        AfterState = Parse(entry.AfterState),
        CreatedAt = entry.CreatedAt,
    };

    private async Task<GridResult<ProjectAuditEntryDto>> HandleCoreAsync(ListProjectAuditTrailQuery request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var query = entries.Query().Where(x => x.ProjectId == project.Id);
        if (request.EventType is { } type)
        {
            query = query.Where(x => x.EventType == type);
        }

        var ordered = query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ProjectAuditListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(Describe);
    }
}
