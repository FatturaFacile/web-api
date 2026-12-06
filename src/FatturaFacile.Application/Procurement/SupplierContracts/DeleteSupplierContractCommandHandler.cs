// <copyright file="DeleteSupplierContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Soft-deletes a supplier contract (Laravel "SupplierContractController::destroy"); a locked contract is refused.
/// </summary>
/// <param name="access">The contract access.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSupplierContractCommandHandler(SupplierContractAccess access, IRepository<SupplierContract> contracts, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteSupplierContractCommand, bool>
{
    /// <inheritdoc />
    public Task<bool> Handle(DeleteSupplierContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteSupplierContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await access.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        contracts.Remove(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
