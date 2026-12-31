// <copyright file="DeleteInternalTransferCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResponsibilityCenters;
using MediatR;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Handles <see cref="DeleteInternalTransferCommand"/>.</summary>
/// <param name="transfers">The transfers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteInternalTransferCommandHandler(IRepository<InternalTransfer> transfers, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteInternalTransferCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteInternalTransferCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var transfer = await transfers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ResponsibilityCenterErrors.TransferNotFound();
        transfers.Remove(transfer);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
