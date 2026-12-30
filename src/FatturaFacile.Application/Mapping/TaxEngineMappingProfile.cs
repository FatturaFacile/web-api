// <copyright file="TaxEngineMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.TaxEngine;
using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the entities of the international tax engine.</summary>
public sealed class TaxEngineMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="TaxEngineMappingProfile"/> class.</summary>
    public TaxEngineMappingProfile()
    {
        _ = CreateMap<TaxEngineOssReturn, OssReturnDto>()
            .ForMember(d => d.LipeExcluded, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore());
        _ = CreateMap<TaxEngineOssReturnLine, OssReturnLineDto>();
        _ = CreateMap<TaxEngineSettings, TaxSettingsDto>();
        _ = CreateMap<TaxEngineVatRateInterval, TaxVatRateIntervalRowDto>()
            .ForMember(d => d.ValidFromDate, o => o.MapFrom(s => s.ValidFrom))
            .ForMember(d => d.ValidToDate, o => o.MapFrom(s => s.ValidTo))
            .ForMember(d => d.PercentageRate, o => o.MapFrom(s => s.Rate))
            .ForMember(d => d.EstvFormCodeCh, o => o.MapFrom(s => s.EstvFormCode))
            .ForMember(d => d.SdiNaturaCodeIt, o => o.MapFrom(s => s.SdiNaturaCode))
            .ForMember(d => d.IsGlobal, o => o.MapFrom(s => s.TenantId == null));
    }
}
