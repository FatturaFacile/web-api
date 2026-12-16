// <copyright file="AnalyticalAccountingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Centers;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Rules;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the analytical accounting module.</summary>
public sealed class AnalyticalAccountingMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="AnalyticalAccountingMappingProfile"/> class.</summary>
    public AnalyticalAccountingMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<AnalyticalCenter, CenterDto>()
            .ForMember(d => d.NameTranslations, o => o.MapFrom(s => AnalyticalJson.ReadNames(s.NameTranslationsJson)))
            .ForMember(d => d.Metadata, o => o.MapFrom(s => AnalyticalJson.ReadMetadata(s.MetadataJson)));
        _ = CreateMap<AnalyticalCenter, CenterRowDto>();
        _ = CreateMap<AnalyticalCenter, CenterTreeNodeDto>()
            .ForMember(d => d.Children, o => o.Ignore());
        _ = CreateMap<AnalyticalDerivationRule, DerivationRuleDto>();
    }
}
