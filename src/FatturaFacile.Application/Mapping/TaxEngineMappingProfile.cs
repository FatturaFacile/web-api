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
    }
}
