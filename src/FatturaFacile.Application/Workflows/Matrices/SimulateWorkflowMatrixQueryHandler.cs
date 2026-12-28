// <copyright file="SimulateWorkflowMatrixQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Handles <see cref="SimulateWorkflowMatrixQuery"/>.</summary>
/// <param name="matrices">The matrices.</param>
/// <param name="evaluator">The evaluator.</param>
public sealed class SimulateWorkflowMatrixQueryHandler(IRepository<WorkflowApprovalMatrix> matrices, WorkflowMatrixEvaluator evaluator)
    : IRequestHandler<SimulateWorkflowMatrixQuery, WorkflowSimulationDto>
{
    /// <inheritdoc/>
    public Task<WorkflowSimulationDto> Handle(SimulateWorkflowMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowSimulationDto> HandleCoreAsync(SimulateWorkflowMatrixQuery request, CancellationToken cancellationToken)
    {
        var id = request.MatrixId.Value;
        if (id is { } wanted && !await matrices.AnyAsync(m => m.Id == wanted, cancellationToken).ConfigureAwait(false))
        {
            throw Exceptions.RequestValidationException.ForField("matrix_id", "The selected matrix id is invalid.");
        }

        var result = await evaluator.EvaluateAsync(request.SubjectType.Value!, request.Attributes.Value!.Value, id, cancellationToken).ConfigureAwait(false);
        var matrix = result.Matrix;
        return new WorkflowSimulationDto(
            matrix is null ? null : new WorkflowSimulationMatrixDto(matrix.Id, matrix.Code, matrix.Name),
            result.UsedDefault,
            result.UsedFallback,
            result.AutoApproved,
            result.Blocked,
            [.. result.Tiers.Select(t => new WorkflowSimulationTierDto(t.TierLevel, t.ApproverType, t.ApproverValue, t.ApprovalType))]);
    }
}
