// <copyright file="CancelContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Handles <see cref="CancelContractCommand"/>.</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CancelContractCommandHandler(
    IRepository<FxDerivativeContract> contracts,
    IRepository<FxContractAllocation> allocations,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CancelContractCommand, ContractDto>
{
    private static readonly string[] Cancellable = [FxContractStatuses.Draft, FxContractStatuses.Active, FxContractStatuses.PartiallyAllocated];

    /// <inheritdoc/>
    public Task<ContractDto> Handle(CancelContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractDto> HandleCoreAsync(CancelContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ContractNotFound();
        if (!Cancellable.Contains(contract.Status, StringComparer.Ordinal))
        {
            throw FxHedgingErrors.ContractNotCancellable(contract.Status);
        }

        if (contract.SettledNotional > 0m)
        {
            throw FxHedgingErrors.ContractHasSettlements();
        }

        var contractId = contract.Id;
        var open = await allocations.ListAsync(a => a.ContractId == contractId && a.Status == FxAllocationStatuses.Open, cancellationToken).ConfigureAwait(false);
        foreach (var allocation in open)
        {
            allocation.Status = FxAllocationStatuses.Cancelled;
            allocations.Update(allocation);
        }

        contract.Status = FxContractStatuses.Cancelled;
        contract.AllocatedNotional = 0m;
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ContractDto>(contract);
    }
}
