// <copyright file="CreateSupplierContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Registers a supplier contract (Laravel "SupplierContractController::store"); the status defaults to draft.
/// </summary>
/// <param name="contracts">The contracts.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSupplierContractCommandHandler(IRepository<SupplierContract> contracts, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateSupplierContractCommand, SupplierContractDto>
{
    /// <inheritdoc />
    public Task<SupplierContractDto> Handle(CreateSupplierContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierContractDto> HandleCoreAsync(CreateSupplierContractCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var contract = new SupplierContract(
            input.SupplierId.Value!.Value,
            ProcurementInputs.Text(input.ContractNumber.Value)!,
            ProcurementInputs.Text(input.Title.Value)!,
            ProcurementInputs.Text(input.ContractType.Value)!,
            input.StartsAt.Value!.Value,
            input.EndsAt.Value!.Value);
        contract.AssignTenant(tenants.TenantId);
        SupplierContractApplier.Apply(contract, input);
        await contracts.AddAsync(contract, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierContractPresenter.Map(contract);
    }
}
