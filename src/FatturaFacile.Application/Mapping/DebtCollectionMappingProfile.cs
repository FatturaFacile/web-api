// <copyright file="DebtCollectionMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DebtCollection.InterestRates;
using FatturaFacile.Application.DebtCollection.Offices;
using FatturaFacile.Application.DebtCollection.Policies;
using FatturaFacile.Domain.DebtCollection;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the dunning module.</summary>
public sealed class DebtCollectionMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="DebtCollectionMappingProfile"/> class.</summary>
    public DebtCollectionMappingProfile()
    {
        _ = CreateMap<DunningPolicy, PolicyDto>()
            .ForMember(d => d.Levels, o => o.Ignore());
        _ = CreateMap<DunningPolicyLevel, PolicyLevelDto>()
            .ForMember(d => d.Channels, o => o.MapFrom(s => DunningChannels.Split(s.Channels)));
        _ = CreateMap<DunningInterestRate, InterestRateDto>()
            .ForMember(d => d.IsGlobal, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<EnforcementOffice, EnforcementOfficeDto>();
    }
}
