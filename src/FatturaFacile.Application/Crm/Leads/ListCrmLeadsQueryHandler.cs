// <copyright file="ListCrmLeadsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="ListCrmLeadsQuery"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="sources">The sources.</param>
/// <param name="grid">The grid.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListCrmLeadsQueryHandler(
    IRepository<CrmLead> leads,
    IRepository<CrmLeadSource> sources,
    IGridQuery grid,
    CrmLeadPresenter presenter)
    : IRequestHandler<ListCrmLeadsQuery, GridResult<CrmLeadDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CrmLeadDto>> Handle(ListCrmLeadsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CrmLeadDto>> HandleCoreAsync(ListCrmLeadsQuery request, CancellationToken cancellationToken)
    {
        var query = leads.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(l => l.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.Rating))
        {
            query = query.Where(l => l.Rating == request.Rating);
        }

        if (!string.IsNullOrEmpty(request.Country))
        {
            var country = request.Country.ToUpperInvariant();
            query = query.Where(l => l.Country == country);
        }

        if (request.AssignedUserId is { } assignee)
        {
            query = query.Where(l => l.AssignedUserId == assignee);
        }

        if (request.MinScore is { } minimum)
        {
            query = query.Where(l => l.Score >= minimum);
        }

        if (!string.IsNullOrEmpty(request.Source))
        {
            var code = request.Source;
            var key = Guid.TryParse(code, out var parsed) ? parsed : Guid.Empty;
            var found = await sources.ListAsync(s => s.Code == code || s.Id == key, cancellationToken).ConfigureAwait(false);
            var ids = found.Select(s => (Guid?)s.Id).ToList();
            query = query.Where(l => ids.Contains(l.LeadSourceId));
        }

        var search = request.Search?.Trim().ToLowerInvariant();
        if (!string.IsNullOrEmpty(search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, RCS1155 // The comparison is translated to SQL.
            query = query.Where(l => ((l.FirstName ?? string.Empty) + " " + (l.LastName ?? string.Empty) + " " + (l.CompanyName ?? string.Empty) + " " + (l.Email ?? string.Empty))
                .ToLower()
                .Contains(search));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, RCS1155
        }

        var ordered = request.Sort switch
        {
            "score" => query.OrderBy(l => l.Score).ThenBy(l => l.Id),
            "created_at" => query.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id),
            "-created_at" => query.OrderByDescending(l => l.CreatedAt).ThenBy(l => l.Id),
            _ => query.OrderByDescending(l => l.Score).ThenByDescending(l => l.CreatedAt),
        };
        var columns = new GridColumnMap<CrmLead>()
            .Add("company_name", l => l.CompanyName)
            .Add("last_name", l => l.LastName)
            .Add("status", l => l.Status)
            .Add("rating", l => l.Rating)
            .Add("score", l => l.Score)
            .Add("country", l => l.Country)
            .Add("created_at", l => l.CreatedAt);
        var page = await grid.ExecuteAsync(ordered, columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var items = await presenter.PresentAsync(page.Page is { } current ? [.. current.Items] : [], cancellationToken).ConfigureAwait(false);
        var byId = items.ToDictionary(l => l.Id);
        return page.Map(l => byId[l.Id]);
    }
}
