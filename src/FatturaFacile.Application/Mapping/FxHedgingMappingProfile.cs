// <copyright file="FxHedgingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.FxHedging.Accounting;
using FatturaFacile.Application.FxHedging.Allocations;
using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.FxHedging.Compliance;
using FatturaFacile.Application.FxHedging.Contracts;
using FatturaFacile.Application.FxHedging.Entries;
using FatturaFacile.Application.FxHedging.MarketRates;
using FatturaFacile.Application.FxHedging.Pooling;
using FatturaFacile.Application.FxHedging.SafeHarbour;
using FatturaFacile.Application.FxHedging.Securities;
using FatturaFacile.Application.FxHedging.Valuations;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the FX hedging module.</summary>
public sealed class FxHedgingMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="FxHedgingMappingProfile"/> class.</summary>
    public FxHedgingMappingProfile()
    {
        _ = CreateMap<FxMarketRate, MarketRateDto>();
        _ = CreateMap<FxDerivativeContract, ContractDto>()
            .ForMember(d => d.AllocatedPercentage, o => o.MapFrom(s => s.NotionalAmount > 0m ? Math.Round(s.AllocatedNotional / s.NotionalAmount * 100m, 2, MidpointRounding.AwayFromZero) : 0m))
            .ForMember(d => d.RemainingNotional, o => o.MapFrom(s => s.NotionalAmount - s.SettledNotional));
        _ = CreateMap<FxContractAllocation, AllocationDto>();
        _ = CreateMap<FxValuation, ValuationDto>();
        _ = CreateMap<FxEntryLine, EntryLineDto>();
        _ = CreateMap<FxAccountingEntry, EntryDto>().ForMember(d => d.Lines, o => o.MapFrom(s => FxEntryLines.Parse(s.Lines)));
        _ = CreateMap<FxSafeHarbourRate, SafeHarbourRateDto>();
        _ = CreateMap<FxComplianceFinding, FindingDto>().ForMember(d => d.Detail, o => o.MapFrom(s => ReadDetail(s.Detail)));
        _ = CreateMap<FxSecuritiesHolding, HoldingDto>();
        _ = CreateMap<FxSecuritiesTransaction, TransactionDto>();
        _ = CreateMap<FxCashPoolParticipant, ParticipantDto>();
        _ = CreateMap<FxSafeHarbourVerdict, SafeHarbourVerdictDto>();
        _ = CreateMap<FxParticipantCompliance, ParticipantComplianceDto>();
        _ = CreateMap<FxCashPoolSweep, SweepDto>();
        _ = CreateMap<FxCashPoolScalarEntry, ScalarMovementDto>();
        _ = CreateMap<FxScalarInterval, ScalarIntervalDto>();
        _ = CreateMap<FxCashPoolLiquidation, LiquidationDto>().ForMember(d => d.Lines, o => o.Ignore());
        _ = CreateMap<FxCashPoolLiquidationLine, LiquidationLineDto>().ForMember(d => d.SafeHarbourDetail, o => o.MapFrom(s => ReadDetail(s.SafeHarbourDetail)));
        _ = CreateMap<FxRateRule, RateRuleDto>();
        _ = CreateMap<FxCashPool, CashPoolDto>()
            .ForMember(d => d.IntercompanyLendingRateRule, o => o.MapFrom(s => FxRateRule.Parse(s.LendingRateRule)))
            .ForMember(d => d.IntercompanyBorrowingRateRule, o => o.MapFrom(s => FxRateRule.Parse(s.BorrowingRateRule)))
            .ForMember(d => d.QuarterLiquidationSchedule, o => o.MapFrom(s => ReadDetail(s.QuarterLiquidationSchedule)))
            .ForMember(d => d.LendingRate, o => o.MapFrom(s => FxRateRule.Parse(s.LendingRateRule).Effective()))
            .ForMember(d => d.BorrowingRate, o => o.MapFrom(s => FxRateRule.Parse(s.BorrowingRateRule).Effective()));
    }

    private static JsonElement? ReadDetail(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
