// <copyright file="PlatformMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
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
        _ = CreateMap<Company, CompanyDto>()
            .ForMember(d => d.Name, o => o.MapFrom(s => s.LegalName))
            .ForMember(d => d.OwnershipPercentage, o => o.MapFrom(s => s.OwnershipPercentage.ToString("0.00", CultureInfo.InvariantCulture)));
        _ = CreateMap<Branch, BranchDto>()
            .ForMember(d => d.BranchType, o => o.MapFrom(s => BranchTypeCodes.ToCode(s.BranchType)));
    }
}
