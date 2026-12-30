// <copyright file="DeleteWorkflowMatrixCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Handles <see cref="DeleteWorkflowMatrixCommand"/>.</summary>
/// <param name="matrices">The matrices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteWorkflowMatrixCommandHandler(IRepository<WorkflowApprovalMatrix> matrices, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteWorkflowMatrixCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteWorkflowMatrixCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteWorkflowMatrixCommand request, CancellationToken cancellationToken)
    {
        var matrix = await matrices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw WorkflowErrors.MatrixNotFound();
        matrix.IsActive = false;
        matrices.Remove(matrix);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
