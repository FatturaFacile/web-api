// <copyright file="ListWorkflowMatricesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Handles <see cref="ListWorkflowMatricesQuery"/>.</summary>
/// <param name="matrices">The matrices.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListWorkflowMatricesQueryHandler(IRepository<WorkflowApprovalMatrix> matrices, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListWorkflowMatricesQuery, GridResult<WorkflowMatrixDto>>
{
    private static readonly GridColumnMap<WorkflowApprovalMatrix> _columns = new GridColumnMap<WorkflowApprovalMatrix>()
        .Add("id", m => m.Id)
        .Add("code", m => m.Code)
        .Add("name", m => m.Name)
        .Add("subject_type", m => m.SubjectType)
        .Add("currency", m => m.Currency)
        .Add("priority", m => m.Priority)
        .Add("is_active", m => m.IsActive)
        .Add("is_default", m => m.IsDefault)
        .Add("created_at", m => m.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<WorkflowMatrixDto>> Handle(ListWorkflowMatricesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WorkflowMatrixDto>> HandleCoreAsync(ListWorkflowMatricesQuery request, CancellationToken cancellationToken)
    {
        var selection = matrices.Query();
        if (!string.IsNullOrWhiteSpace(request.SubjectType))
        {
            var subject = request.SubjectType;
            selection = selection.Where(m => m.SubjectType == subject);
        }

        var ordered = selection.OrderBy(m => m.Priority).ThenBy(m => m.Code);
        var result = await grid.ExecuteAsync(ordered, _columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<WorkflowMatrixDto>);
    }
}
