// <copyright file="CreditManagementMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CreditManagement.Dunning;
using FatturaFacile.Application.CreditManagement.Insurance;
using FatturaFacile.Application.CreditManagement.LimitRequests;
using FatturaFacile.Application.CreditManagement.Scorecard;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the credit management.</summary>
public sealed class CreditManagementMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="CreditManagementMappingProfile"/> class.</summary>
    public CreditManagementMappingProfile()
    {
        _ = CreateMap<CreditScorecardFactor, ScorecardFactorDto>();
        _ = CreateMap<CreditRatingBand, RatingBandDto>();
        _ = CreateMap<CreditLimitRequest, LimitRequestDto>()
            .ForMember(d => d.CustomerName, o => o.Ignore());
        _ = CreateMap<CreditScore, ScoreDto>()
            .ForMember(d => d.Breakdown, o => o.MapFrom(s => ScoreBreakdownJson.Read(s.Breakdown)))
            .ForMember(d => d.CustomerName, o => o.Ignore());
        _ = CreateMap<CreditInsurancePolicy, InsurancePolicyDto>()
            .ForMember(d => d.GrantedTotal, o => o.Ignore())
            .ForMember(d => d.IsInForce, o => o.Ignore());
        _ = CreateMap<CreditInsuranceCover, InsuranceCoverDto>()
            .ForMember(d => d.CustomerName, o => o.Ignore());
        _ = CreateMap<CreditDunningStep, DunningStepDto>();
        _ = CreateMap<CreditDunningStrategy, DunningStrategyDto>()
            .ForMember(d => d.Steps, o => o.Ignore());
    }
}
