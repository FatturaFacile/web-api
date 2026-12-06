// <copyright file="UpdateSupplierContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Changes the fields that were sent of a supplier contract (Laravel "SupplierContractController::update"); a locked contract
/// is refused.
/// </summary>
/// <param name="access">The contract access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateSupplierContractCommandHandler(SupplierContractAccess access, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateSupplierContractCommand, SupplierContractDto>
{
    /// <inheritdoc />
    public Task<SupplierContractDto> Handle(UpdateSupplierContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierContractDto> HandleCoreAsync(UpdateSupplierContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await access.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        SupplierContractApplier.Apply(contract, request.Input);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierContractPresenter.Map(contract);
    }
}
