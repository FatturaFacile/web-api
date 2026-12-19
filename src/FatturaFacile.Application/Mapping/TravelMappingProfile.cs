// <copyright file="TravelMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Travel;
using FatturaFacile.Domain.Travel;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the travel expense entities.</summary>
public sealed class TravelMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="TravelMappingProfile"/> class.</summary>
    public TravelMappingProfile()
    {
        _ = CreateMap<TravelPerDiemRate, TravelPerDiemRateDto>();
        _ = CreateMap<TravelMileageRate, TravelMileageRateDto>();
        _ = CreateMap<TravelLeg, TravelLegDto>();
        _ = CreateMap<TravelMileageClaim, TravelMileageClaimDto>();
        _ = CreateMap<TravelPerDiemDay, TravelPerDiemDayDto>();
        _ = CreateMap<TravelTrip, TravelTripDto>()
            .ForMember(d => d.Employee, o => o.Ignore())
            .ForMember(d => d.Legs, o => o.Ignore())
            .ForMember(d => d.PerDiemDays, o => o.Ignore())
            .ForMember(d => d.MileageClaims, o => o.Ignore());
    }
}
