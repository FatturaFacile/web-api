// <copyright file="F24MappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Treasury.F24;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the F24 entities to their DTOs.</summary>
public sealed class F24MappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="F24MappingProfile"/> class.</summary>
    public F24MappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<F24TaxCode, F24TaxCodeDto>();
        _ = CreateMap<F24TaxCredit, F24TaxCreditDto>();
        _ = CreateMap<F24Delegation, F24DelegationDto>()
            .ForCtorParam(nameof(F24DelegationDto.Lines), options => options.MapFrom(_ => (IReadOnlyList<F24DelegationLineDto>?)null));
        _ = CreateMap<F24DelegationLine, F24DelegationLineDto>()
            .ForCtorParam(nameof(F24DelegationLineDto.ImuFlags), options => options.MapFrom(line => ReadFlags(line.ImuFlags)));
    }

    private static F24ImuFlags? ReadFlags(string? json) => json is null ? null : JsonSerializer.Deserialize<F24ImuFlags>(json);
}
