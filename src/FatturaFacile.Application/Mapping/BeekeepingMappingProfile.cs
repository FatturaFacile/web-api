// <copyright file="BeekeepingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Beekeeping;
using FatturaFacile.Domain.Beekeeping;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper profile for the beekeeping module.
/// </summary>
public sealed class BeekeepingMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BeekeepingMappingProfile"/> class.
    /// </summary>
    public BeekeepingMappingProfile()
    {
        _ = CreateMap<Apiary, ApiaryDto>()
            .ForMember(d => d.HivesCount, o => o.Ignore());

        _ = CreateMap<Hive, HiveDto>()
            .ForMember(d => d.Apiary, o => o.Ignore())
            .ForMember(d => d.WithdrawalLock, o => o.Ignore())
            .ForMember(d => d.Alerts, o => o.Ignore());

        _ = CreateMap<VarroaCount, VarroaCountDto>();
        _ = CreateMap<NomadismMovement, NomadismMovementDto>();

        _ = CreateMap<HiveInspection, HiveInspectionDto>()
            .ForMember(d => d.Alerts, o => o.MapFrom(s => BeekeepingJson.ReadStrings(s.AlertsJson)));
    }
}
