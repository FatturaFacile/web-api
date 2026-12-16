// <copyright file="FxHedgingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.Contracts;
using FatturaFacile.Application.FxHedging.MarketRates;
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
    }
}
