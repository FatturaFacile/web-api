// <copyright file="ShopFloorMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ShopFloor.JobCards;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the shop floor entities.</summary>
public sealed class ShopFloorMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ShopFloorMappingProfile"/> class.</summary>
    public ShopFloorMappingProfile()
    {
        _ = CreateMap<ManufacturingJobCard, JobCardDto>();
    }
}
