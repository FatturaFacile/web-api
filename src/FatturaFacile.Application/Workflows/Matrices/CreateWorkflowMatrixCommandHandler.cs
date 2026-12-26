// <copyright file="CreateWorkflowMatrixCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Handles <see cref="CreateWorkflowMatrixCommand"/>.</summary>
/// <param name="matrices">The matrices.</param>
/// <param name="writer">The writer.</param>
/// <param name="tenant">The current tenant.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateWorkflowMatrixCommandHandler(
    IRepository<WorkflowApprovalMatrix> matrices,
    WorkflowMatrixWriter writer,
    ITenantProvider tenant,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateWorkflowMatrixCommand, WorkflowMatrixDto>
{
    /// <inheritdoc/>
    public Task<WorkflowMatrixDto> Handle(CreateWorkflowMatrixCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowMatrixDto> HandleCoreAsync(CreateWorkflowMatrixCommand request, CancellationToken cancellationToken)
    {
        var matrix = new WorkflowApprovalMatrix();
        matrix.AssignTenant(tenant.TenantId);
        await writer.ApplyAsync(matrix, request.Fields, cancellationToken).ConfigureAwait(false);
        await matrices.AddAsync(matrix, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkflowMatrixDto>(matrix);
    }
}
