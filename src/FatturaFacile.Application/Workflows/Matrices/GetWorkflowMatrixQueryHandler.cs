// <copyright file="GetWorkflowMatrixQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Handles <see cref="GetWorkflowMatrixQuery"/>.</summary>
/// <param name="matrices">The matrices.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetWorkflowMatrixQueryHandler(IRepository<WorkflowApprovalMatrix> matrices, IMapper mapper)
    : IRequestHandler<GetWorkflowMatrixQuery, WorkflowMatrixDto>
{
    /// <inheritdoc/>
    public Task<WorkflowMatrixDto> Handle(GetWorkflowMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowMatrixDto> HandleCoreAsync(GetWorkflowMatrixQuery request, CancellationToken cancellationToken) =>
        mapper.Map<WorkflowMatrixDto>(await matrices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw WorkflowErrors.MatrixNotFound());
}
