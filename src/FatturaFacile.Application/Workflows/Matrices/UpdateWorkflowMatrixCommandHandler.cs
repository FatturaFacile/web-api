// <copyright file="UpdateWorkflowMatrixCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Handles <see cref="UpdateWorkflowMatrixCommand"/>.</summary>
/// <param name="matrices">The matrices.</param>
/// <param name="writer">The writer.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateWorkflowMatrixCommandHandler(
    IRepository<WorkflowApprovalMatrix> matrices,
    WorkflowMatrixWriter writer,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateWorkflowMatrixCommand, WorkflowMatrixDto>
{
    /// <inheritdoc/>
    public Task<WorkflowMatrixDto> Handle(UpdateWorkflowMatrixCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowMatrixDto> HandleCoreAsync(UpdateWorkflowMatrixCommand request, CancellationToken cancellationToken)
    {
        var matrix = await matrices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw WorkflowErrors.MatrixNotFound();
        await writer.ApplyAsync(matrix, request.Fields, cancellationToken).ConfigureAwait(false);
        matrices.Update(matrix);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkflowMatrixDto>(matrix);
    }
}
