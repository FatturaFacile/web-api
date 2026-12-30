// <copyright file="AnalyticsDssMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The maps of the executive decision support system.</summary>
public sealed class AnalyticsDssMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="AnalyticsDssMappingProfile"/> class.</summary>
    public AnalyticsDssMappingProfile()
    {
        _ = CreateMap<Company, DssLegalEntityDto>().ForCtorParam(nameof(DssLegalEntityDto.Name), o => o.MapFrom(c => c.LegalName));
    }
}
