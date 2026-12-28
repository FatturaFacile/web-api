// <copyright file="MultiCountryTaxEngineMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.MultiCountryTaxEngine;
using FatturaFacile.Domain.MultiCountryTaxEngine;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the entities of the multi-country tax engine.</summary>
public sealed class MultiCountryTaxEngineMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="MultiCountryTaxEngineMappingProfile"/> class.</summary>
    public MultiCountryTaxEngineMappingProfile()
    {
        _ = CreateMap<TaxJurisdiction, TaxJurisdictionDto>()
            .ForMember(d => d.RateVersions, o => o.Ignore());
        _ = CreateMap<TaxJurisdictionRate, TaxRateVersionDto>();
        _ = CreateMap<TaxMatrixRule, TaxMatrixRuleDto>();
        _ = CreateMap<ViDaDrrSubmission, ViDaDrrSubmissionDto>()
            .ForMember(d => d.DrrPayload, o => o.MapFrom((s, _) => JsonSerializer.Deserialize<JsonElement>(s.DrrPayload)));
    }
}
