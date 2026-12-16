// <copyright file="AllocateContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Allocations;

/// <summary>
/// Handles <see cref="AllocateContractCommand"/> (Laravel "AllocateFxForwardToCommercialItemHandler"). A purchase side document (supplier invoice,
/// purchase order) must be in the buy currency of the contract, a sale side one (customer invoice, sales order) in its sell currency. The amount may
/// not exceed what is still open on the document (net of the other allocations) nor the free notional of the contract; the buy currency equivalent of
/// a sale side amount is the amount divided by the contract rate.
/// </summary>
/// <param name="contracts">The contracts.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="items">The commercial documents.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AllocateContractCommandHandler(
    IRepository<FxDerivativeContract> contracts,
    IRepository<FxContractAllocation> allocations,
    FxCommercialItems items,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<AllocateContractCommand, AllocationDto>
{
    private const decimal Tolerance = 0.01m;

    private static readonly string[] Allocatable = [FxContractStatuses.Active, FxContractStatuses.PartiallyAllocated];

    /// <inheritdoc/>
    public Task<AllocationDto> Handle(AllocateContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AllocationDto> HandleCoreAsync(AllocateContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.ContractId, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ContractNotFound();
        if (!Allocatable.Contains(contract.Status, StringComparer.Ordinal))
        {
            throw FxHedgingErrors.ContractNotAllocatable(contract.Status);
        }

        if (string.Equals(contract.HedgePurpose, FxHedgePurposes.SpeculativeNonHedge, StringComparison.Ordinal))
        {
            throw FxHedgingErrors.SpeculativeCannotBeAllocated();
        }

        var amount = FxFormat.Money(request.AllocatedAmount.Value!.Value);
        if (amount <= 0m)
        {
            throw FxHedgingErrors.AllocationAmountInvalid();
        }

        var itemType = request.ItemType.Value!;
        var itemId = request.ItemId.Value!.Value;
        var item = await items.ResolveAsync(itemType, itemId, cancellationToken).ConfigureAwait(false);
        var payable = FxCommercialItems.IsPayable(itemType);
        var expected = payable ? contract.BuyCurrency : contract.SellCurrency;
        if (!string.Equals(item.Currency, expected, StringComparison.Ordinal))
        {
            throw FxHedgingErrors.ItemCurrencyMismatch(expected, item.Currency);
        }

        var open = item.Outstanding - await items.AllocatedElsewhereAsync(itemType, itemId, cancellationToken).ConfigureAwait(false);
        if (amount > open + Tolerance)
        {
            throw FxHedgingErrors.AllocationExceedsItem(FxFormat.Text(open));
        }

        var strike = contract.ForwardStrikeRate;
        var notional = FxFormat.Money(payable ? amount : amount / strike);
        var free = contract.NotionalAmount - contract.AllocatedNotional;
        if (notional > free + Tolerance)
        {
            throw FxHedgingErrors.AllocationExceedsContract(FxFormat.Text(free));
        }

        var allocation = new FxContractAllocation
        {
            ContractId = contract.Id,
            ItemType = itemType,
            ItemId = itemId,
            ItemReference = item.Reference,
            ItemCurrency = item.Currency,
            ItemDueDate = item.DueDate,
            AllocatedAmount = amount,
            AllocatedNotional = notional,
            LockedRate = strike,
            Status = FxAllocationStatuses.Open,
        };
        await allocations.AddAsync(allocation, cancellationToken).ConfigureAwait(false);
        contract.AllocatedNotional = FxFormat.Money(contract.AllocatedNotional + notional);
        contract.Status = FxContractStatuses.PartiallyAllocated;
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AllocationDto>(allocation);
    }
}
