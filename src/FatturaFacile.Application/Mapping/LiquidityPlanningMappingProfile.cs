// <copyright file="LiquidityPlanningMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LiquidityPlanning.Alerts;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.LiquidityPlanning.ManualItems;
using FatturaFacile.Application.LiquidityPlanning.Scenarios;
using FatturaFacile.Application.LiquidityPlanning.Settings;
using FatturaFacile.Domain.LiquidityPlanning;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the liquidity planning module.</summary>
public sealed class LiquidityPlanningMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="LiquidityPlanningMappingProfile"/> class.</summary>
    public LiquidityPlanningMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<LiquiditySettings, LiquiditySettingsDto>()
            .ForMember(d => d.ShareCapital, o => o.MapFrom(s => LiquidityFormat.OptionalMoney(s.ShareCapital)))
            .ForMember(d => d.LegalMinimumCapital, o => o.MapFrom(s => LiquidityFormat.OptionalMoney(s.LegalMinimumCapital)))
            .ForMember(d => d.MinimumLiquidity, o => o.MapFrom(s => LiquidityFormat.Money(s.MinimumLiquidity)))
            .ForMember(d => d.DscrCriticalThreshold, o => o.MapFrom(s => LiquidityFormat.Money(s.DscrCriticalThreshold)))
            .ForMember(d => d.DscrWarningThreshold, o => o.MapFrom(s => LiquidityFormat.Money(s.DscrWarningThreshold)))
            .ForMember(d => d.MaxPfnEbitda, o => o.MapFrom(s => LiquidityFormat.Money(s.MaxPfnEbitda)))
            .ForMember(d => d.EbitdaOverride, o => o.MapFrom(s => LiquidityFormat.OptionalMoney(s.EbitdaOverride)))
            .ForMember(d => d.NetEquityOverride, o => o.MapFrom(s => LiquidityFormat.OptionalMoney(s.NetEquityOverride)))
            .ForMember(d => d.NotifyEmails, o => o.MapFrom(s => LiquidityFormat.Emails(s.NotifyEmailsJson)))
            .ForMember(d => d.PayrollMonthlyOverride, o => o.MapFrom(s => LiquidityFormat.OptionalMoney(s.PayrollMonthlyOverride)))
            .ForMember(d => d.TaxMonthlyEstimate, o => o.MapFrom(s => LiquidityFormat.OptionalMoney(s.TaxMonthlyEstimate)));
        _ = CreateMap<ForecastManualItem, ManualItemDto>()
            .ForMember(d => d.Amount, o => o.MapFrom(s => LiquidityFormat.Money(s.Amount)));
        _ = CreateMap<WhatIfScenario, WhatIfScenarioDto>()
            .ForMember(d => d.Levers, o => o.MapFrom(s => Levers.FromJson(s.LeversJson).ToDto()));
        _ = CreateMap<LiquidityAlert, LiquidityAlertDto>()
            .ForMember(d => d.Params, o => o.MapFrom(s => LiquidityFormat.AlertParams(s.ParamsJson)));
    }
}
