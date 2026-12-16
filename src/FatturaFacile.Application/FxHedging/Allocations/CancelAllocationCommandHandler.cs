// <copyright file="CancelAllocationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Allocations;

/// <summary>Handles <see cref="CancelAllocationCommand"/> (Laravel "AllocateFxForwardToCommercialItemHandler::cancel").</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CancelAllocationCommandHandler(
    IRepository<FxDerivativeContract> contracts,
    IRepository<FxContractAllocation> allocations,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CancelAllocationCommand, AllocationDto>
{
    /// <inheritdoc/>
    public Task<AllocationDto> Handle(CancelAllocationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AllocationDto> HandleCoreAsync(CancelAllocationCommand request, CancellationToken cancellationToken)
    {
        var allocation = await allocations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.AllocationNotFound();
        if (!string.Equals(allocation.Status, FxAllocationStatuses.Open, StringComparison.Ordinal) || allocation.SettledAmount > 0m)
        {
            throw FxHedgingErrors.AllocationNotOpen();
        }

        var contract = await contracts.GetByIdAsync(allocation.ContractId, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ContractNotFound();
        allocation.Status = FxAllocationStatuses.Cancelled;
        allocations.Update(allocation);

        var allocationId = allocation.Id;
        var contractId = contract.Id;
        var kept = await allocations.ListAsync(a => a.ContractId == contractId && a.Id != allocationId && a.Status != FxAllocationStatuses.Cancelled, cancellationToken).ConfigureAwait(false);
        var remaining = FxFormat.Money(kept.Sum(a => a.AllocatedNotional));
        contract.AllocatedNotional = remaining;
        if (remaining <= 0m && !string.Equals(contract.Status, FxContractStatuses.Settled, StringComparison.Ordinal))
        {
            contract.Status = FxContractStatuses.Active;
        }

        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AllocationDto>(allocation);
    }
}
