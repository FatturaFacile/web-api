// <copyright file="WorkflowInstanceListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The server-side grid of instances.</summary>
/// <param name="definitions">The definitions.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="presenter">The presenter.</param>
public sealed class WorkflowInstanceListing(IRepository<WorkflowDefinition> definitions, IGridQuery grid, WorkflowInstancePresenter presenter)
{
    private static readonly GridColumnMap<WorkflowInstanceRow> _columns = new GridColumnMap<WorkflowInstanceRow>()
        .Add("id", r => r.Instance.Id)
        .Add("approvable_type", r => r.Instance.ApprovableType)
        .Add("approvable_id", r => r.Instance.ApprovableId)
        .Add("status", r => r.Instance.Status)
        .Add("started_at", r => r.Instance.StartedAt)
        .Add("completed_at", r => r.Instance.CompletedAt)
        .Add("created_at", r => r.Instance.CreatedAt)
        .Add("process", r => r.WorkflowName)
        .Add("workflow_name", r => r.WorkflowName)
        .Add("workflow_code", r => r.WorkflowCode)
        .Add("definition.name", r => r.WorkflowName);

    /// <summary>A page of the selection, newest first.</summary>
    /// <param name="selection">The selection.</param>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<GridResult<WorkflowInstanceDto>> ReadAsync(IQueryable<WorkflowInstance> selection, GridRequest request, CancellationToken cancellationToken)
    {
        var rows =
            from instance in selection
            from definition in definitions.Query().Where(d => d.Id == instance.WorkflowDefinitionId).DefaultIfEmpty()
            select new WorkflowInstanceRow { Instance = instance, WorkflowCode = definition.Code, WorkflowName = definition.Name };
        var ordered = rows.OrderByDescending(r => r.Instance.StartedAt).ThenByDescending(r => r.Instance.Id);
        var result = await grid.ExecuteAsync(ordered, _columns, request, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<WorkflowInstanceDto>(values);
        }

        var found = result.Page!;
        var items = await presenter.ListAsync([.. found.Items.Select(r => r.Instance)], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<WorkflowInstanceDto>(items, found.Total, found.CurrentPage, found.PerPage));
    }
}
