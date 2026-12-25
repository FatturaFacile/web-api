// <copyright file="CorporateGroupMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the corporate group entities to their DTOs.</summary>
public sealed class CorporateGroupMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="CorporateGroupMappingProfile"/> class.</summary>
    public CorporateGroupMappingProfile()
    {
        _ = CreateMap<CompanySite, CompanySiteDto>();
        _ = CreateMap<CompanyMember, CompanyMemberDto>();
        _ = CreateMap<CompanyAccountingSetting, CompanyAccountingSettingDto>();
        _ = CreateMap<Company, CompanyDetailDto>()
            .IncludeBase<Company, CompanyDto>()
            .ForMember(d => d.Sites, o => o.Ignore())
            .ForMember(d => d.AccountingSettings, o => o.Ignore());
    }
}
