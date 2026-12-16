// <copyright file="ComputeMtmCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Accounting;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.FxHedging.Contracts;
using FatturaFacile.Application.FxHedging.Entries;
using FatturaFacile.Application.FxHedging.Pricing;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Valuations;

/// <summary>
/// Handles <see cref="ComputeMtmCommand"/> (Laravel "ComputeFxDerivativeMarkToMarketHandler"): the remaining notional of the contract is valued with
/// the forward of the maturity (stored points, or the interest rate parity at level 3 of the hierarchy) discounted at the money market rate of the
/// sell currency. The carrying amount follows the standard of the jurisdiction of the contract (OIC 32 at fair value; Art. 960b CO may carry a
/// speculative derivative without observable market at no more than zero). The cumulative effective and ineffective split goes to the contract; the
/// entry books the change since the previous valuation.
/// </summary>
/// <param name="contracts">The contracts.</param>
/// <param name="valuations">The valuations.</param>
/// <param name="entries">The accounting entries.</param>
/// <param name="rates">The rate book.</param>
/// <param name="strategies">The accounting strategies.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ComputeMtmCommandHandler(
    IRepository<FxDerivativeContract> contracts,
    IRepository<FxValuation> valuations,
    IRepository<FxAccountingEntry> entries,
    FxRateBook rates,
    FxAccountingStrategies strategies,
    FxLedgerPoster poster,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<ComputeMtmCommand, MtmResultDto>
{
    private static readonly string[] Valuable = [FxContractStatuses.Active, FxContractStatuses.PartiallyAllocated];

    /// <inheritdoc/>
    public Task<MtmResultDto> Handle(ComputeMtmCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MtmResultDto> HandleCoreAsync(ComputeMtmCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.ContractId, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ContractNotFound();
        if (!Valuable.Contains(contract.Status, StringComparer.Ordinal))
        {
            throw FxHedgingErrors.ContractNotValuable(contract.Status);
        }

        var remaining = contract.NotionalAmount - contract.SettledNotional;
        if (remaining <= 0m)
        {
            throw FxHedgingErrors.ContractFullySettled();
        }

        var date = request.ValuationDate.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        var forward = await rates.ForwardAsync(contract.BuyCurrency, contract.SellCurrency, date, contract.MaturityDate, cancellationToken).ConfigureAwait(false);
        var toReporting = await rates.RequireSpotAsync(contract.SellCurrency, contract.ReportingCurrency, date, cancellationToken).ConfigureAwait(false);
        var snapshot = new FxMarketSnapshot(forward.Spot, forward.Forward, FxHedgingDefaults.InterestRate(contract.SellCurrency), toReporting, forward.Observable);
        var terms = new FxDerivativeTerms(
            contract.InstrumentType,
            remaining,
            contract.ForwardStrikeRate,
            contract.SpotRateAtInception,
            contract.SwapPoints,
            contract.OptionCapRate,
            contract.OptionFloorRate,
            contract.ValueDate,
            contract.MaturityDate);
        var valuation = FxForwardPricer.Value(terms, snapshot, date);
        var strategy = strategies.ForJurisdiction(contract.Jurisdiction);
        var carrying = strategy.CarryingAmount(contract.HedgePurpose, valuation.FairValueReporting, valuation.Observable);
        var split = FxHedgeEffectiveness.Split(contract.HedgePurpose, carrying, valuation.HypotheticalFairValueReporting);
        var description = contract.ContractCode + " " + date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var context = new FxValuationContext(
            contract.HedgePurpose,
            contract.CarryingAmount,
            carrying,
            FxFormat.Money(split.Effective - contract.EffectivePortionMtm),
            FxFormat.Money(split.Ineffective - contract.IneffectivePortionMtm),
            description);
        var lines = strategy.ValuationEntries(context);

        // A valuation of the same day replaces the previous one.
        var contractId = contract.Id;
        var sameDay = await valuations.ListAsync(v => v.ContractId == contractId && v.ValuationDate == date, cancellationToken).ConfigureAwait(false);
        var row = sameDay.Count > 0 ? sameDay[0] : new FxValuation { ContractId = contractId, ValuationDate = date };
        row.SpotRate = valuation.SpotRate;
        row.ForwardRate = valuation.ForwardRate;
        row.DiscountFactor = valuation.DiscountFactor;
        row.FairValueSellCurrency = valuation.FairValueSellCurrency;
        row.FairValue = valuation.FairValueReporting;
        row.CarryingAmount = carrying;
        row.HypotheticalFairValue = valuation.HypotheticalFairValueReporting;
        row.EffectivePortion = split.Effective;
        row.IneffectivePortion = split.Ineffective;
        row.OffsetRatio = split.OffsetRatio;
        row.WithinCorridor = split.WithinCorridor;
        row.MarketObservable = valuation.Observable;
        row.HierarchyLevel = valuation.Observable ? FxHierarchyLevels.Level2 : FxHierarchyLevels.Level3;
        row.ReportingCurrency = contract.ReportingCurrency;
        if (sameDay.Count > 0)
        {
            valuations.Update(row);
        }
        else
        {
            await valuations.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        contract.MarkToMarketFairValue = valuation.FairValueReporting;
        contract.CarryingAmount = carrying;
        contract.EffectivePortionMtm = split.Effective;
        contract.IneffectivePortionMtm = split.Ineffective;
        contract.LastMtmValuationDate = date;
        contracts.Update(contract);

        FxAccountingEntry? entry = null;
        if (lines.Count > 0)
        {
            entry = new FxAccountingEntry
            {
                ContractId = contractId,
                ValuationId = row.Id,
                EventType = FxEntryEvents.Valuation,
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
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new MtmResultDto
        {
            Contract = mapper.Map<ContractDto>(contract),
            Valuation = mapper.Map<ValuationDto>(row),
            Entry = entry is null ? null : mapper.Map<EntryDto>(entry),
            Effectiveness = new EffectivenessDto { OffsetRatio = split.OffsetRatio, WithinCorridor = split.WithinCorridor },
        };
    }
}
