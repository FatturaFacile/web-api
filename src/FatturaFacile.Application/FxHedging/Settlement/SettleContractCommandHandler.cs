// <copyright file="SettleContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.FxHedging.Accounting;
using FatturaFacile.Application.FxHedging.Allocations;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.FxHedging.Contracts;
using FatturaFacile.Application.FxHedging.Entries;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Settlement;

/// <summary>
/// Handles <see cref="SettleContractCommand"/> (Laravel "SettleFxForwardHandler"). Rates are sell currency per buy currency; K is the contract rate and
/// S the spot of the settlement. Purchase side item (the company buys the currency, amount A in the buy currency): hedged cost A x K, unhedged cost
/// A x S, result (S - K) x A in the sell currency (a gain when the spot is above the locked rate). Sale side item (the company sells the currency,
/// amount A in the sell currency): hedged proceeds A / K, unhedged A / S, result in the buy currency. The result is converted to the reporting
/// currency at the spot of the day. The share of the contract settled is booked: the carrying amount of the share is released against the cash, the
/// difference is the realised result, and the hedge reserve of the share is recycled to the income statement.
/// </summary>
/// <param name="contracts">The contracts.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="entries">The accounting entries.</param>
/// <param name="rates">The rate book.</param>
/// <param name="strategies">The accounting strategies.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SettleContractCommandHandler(
    IRepository<FxDerivativeContract> contracts,
    IRepository<FxContractAllocation> allocations,
    IRepository<FxAccountingEntry> entries,
    FxRateBook rates,
    FxAccountingStrategies strategies,
    FxLedgerPoster poster,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<SettleContractCommand, SettlementResultDto>
{
    private const decimal Tolerance = 0.01m;

    private static readonly string[] Settleable = [FxContractStatuses.Active, FxContractStatuses.PartiallyAllocated];

    /// <inheritdoc/>
    public Task<SettlementResultDto> Handle(SettleContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SettlementResultDto> HandleCoreAsync(SettleContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.ContractId, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ContractNotFound();
        if (!Settleable.Contains(contract.Status, StringComparer.Ordinal))
        {
            throw FxHedgingErrors.ContractNotSettleable(contract.Status);
        }

        FxContractAllocation? allocation = null;
        if (request.AllocationId.Value is { } allocationId)
        {
            allocation = await allocations.GetByIdAsync(allocationId, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.AllocationNotFound();
            if (allocation.ContractId != contract.Id || !string.Equals(allocation.Status, FxAllocationStatuses.Open, StringComparison.Ordinal))
            {
                throw FxHedgingErrors.AllocationNotOpen();
            }
        }

        var date = request.SettlementDate.Value!.Value;
        var strike = contract.ForwardStrikeRate;
        var spot = request.SpotRate.Value is { } given
            ? given
            : await rates.RequireSpotAsync(contract.BuyCurrency, contract.SellCurrency, date, cancellationToken).ConfigureAwait(false);
        if (spot <= 0m)
        {
            throw FxHedgingErrors.RateNotPositive();
        }

        var payable = allocation is null || FxCommercialItems.IsPayable(allocation.ItemType);
        var remainingItem = allocation is null ? (decimal?)null : allocation.AllocatedAmount - allocation.SettledAmount;
        var amount = request.Amount.Value is { } asked ? FxFormat.Money(asked) : remainingItem ?? (contract.NotionalAmount - contract.SettledNotional);
        if (amount <= 0m || (remainingItem is { } left && amount > left + Tolerance))
        {
            throw FxHedgingErrors.SettlementAmountInvalid();
        }

        decimal notional;
        decimal hedged;
        decimal unhedged;
        decimal result;
        string legCurrency;
        if (payable)
        {
            notional = amount;
            hedged = amount * strike;
            unhedged = amount * spot;
            result = unhedged - hedged;
            legCurrency = contract.SellCurrency;
        }
        else
        {
            notional = FxFormat.Money(amount / strike);
            hedged = amount / strike;
            unhedged = amount / spot;
            result = hedged - unhedged;
            legCurrency = contract.BuyCurrency;
        }

        var remainingNotional = contract.NotionalAmount - contract.SettledNotional;
        if (notional > remainingNotional + Tolerance)
        {
            throw FxHedgingErrors.SettlementExceedsContract(FxFormat.Text(remainingNotional));
        }

        var rate = await rates.RequireSpotAsync(legCurrency, contract.ReportingCurrency, date, cancellationToken).ConfigureAwait(false);
        var resultReporting = FxFormat.Money(result * rate);
        var hedgedReporting = FxFormat.Money(hedged * rate);
        var unhedgedReporting = FxFormat.Money(unhedged * rate);
        var share = notional >= remainingNotional ? 1m : notional / remainingNotional;
        var strategy = strategies.ForJurisdiction(contract.Jurisdiction);
        var description = contract.ContractCode + " " + date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var context = new FxSettlementContext(contract.HedgePurpose, share, contract.CarryingAmount, contract.EffectivePortionMtm, resultReporting, description);

        var created = new List<FxAccountingEntry>();
        foreach (var (eventType, lines) in new[]
        {
            (FxEntryEvents.Settlement, strategy.SettlementEntries(context)),
            (FxEntryEvents.Recycling, strategy.RecyclingEntries(context)),
        })
        {
            if (lines.Count == 0)
            {
                continue;
            }

            var entry = new FxAccountingEntry
            {
                ContractId = contract.Id,
                AllocationId = allocation?.Id,
                EventType = eventType,
                EntryDate = date,
                Standard = strategy.Standard,
                Jurisdiction = contract.Jurisdiction,
                Description = description,
                Lines = FxEntryLines.Serialize(lines),
                TotalAmount = FxEntryLines.Total(lines),
                Status = FxEntryStatuses.Proposed,
            };
            await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
            if (request.PostToLedger.Value == true)
            {
                _ = await poster.PostAsync(entry, cancellationToken).ConfigureAwait(false);
            }

            created.Add(entry);
        }

        var keep = 1m - share;
        var settledNotional = contract.SettledNotional + notional;
        contract.SettledNotional = FxFormat.Money(settledNotional);
        contract.MarkToMarketFairValue = FxFormat.Money(contract.MarkToMarketFairValue * keep);
        contract.CarryingAmount = FxFormat.Money(contract.CarryingAmount * keep);
        contract.EffectivePortionMtm = FxFormat.Money(contract.EffectivePortionMtm * keep);
        contract.IneffectivePortionMtm = FxFormat.Money(contract.IneffectivePortionMtm * keep);
        if (settledNotional + Tolerance >= contract.NotionalAmount)
        {
            contract.Status = FxContractStatuses.Settled;
        }

        contracts.Update(contract);

        if (allocation is not null)
        {
            var settledItem = allocation.SettledAmount + amount;
            allocation.SettledAmount = FxFormat.Money(settledItem);
            allocation.SettlementDate = date;
            allocation.SettlementSpotRate = FxFormat.Rate(spot);
            allocation.HedgedValueReporting = FxFormat.Money((allocation.HedgedValueReporting ?? 0m) + hedgedReporting);
            allocation.UnhedgedValueReporting = FxFormat.Money((allocation.UnhedgedValueReporting ?? 0m) + unhedgedReporting);
            allocation.RealizedResult = FxFormat.Money((allocation.RealizedResult ?? 0m) + resultReporting);
            allocation.Status = settledItem + Tolerance >= allocation.AllocatedAmount ? FxAllocationStatuses.Settled : FxAllocationStatuses.Open;
            allocations.Update(allocation);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new SettlementResultDto
        {
            Contract = mapper.Map<ContractDto>(contract),
            Allocation = allocation is null ? null : mapper.Map<AllocationDto>(allocation),
            Result = new SettlementFiguresDto
            {
                SettlementSpotRate = FxFormat.Rate(spot),
                LockedRate = strike,
                Amount = FxFormat.Money(amount),
                SettledNotional = FxFormat.Money(notional),
                HedgedValueReporting = hedgedReporting,
                UnhedgedValueReporting = unhedgedReporting,
                RealizedResultReporting = resultReporting,
                ResultCurrency = legCurrency,
            },
            Entries = [.. created.Select(mapper.Map<EntryDto>)],
        };
    }
}
