// <copyright file="PlatformMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Platform.Branches;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper maps of the platform entities; every map is projectable to SQL ("ProjectTo").
/// </summary>
public sealed class PlatformMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlatformMappingProfile"/> class.
    /// </summary>
    public PlatformMappingProfile()
    {
        _ = CreateMap<Company, CompanyDto>();
        _ = CreateMap<Branch, BranchDto>()
            .ForMember(d => d.BranchType, o => o.MapFrom(s => BranchTypeCodes.ToCode(s.BranchType)));
    }
}
