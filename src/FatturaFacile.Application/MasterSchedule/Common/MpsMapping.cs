// <copyright file="MpsMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.MasterSchedule;

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>The maps of the master production schedule.</summary>
public sealed class MpsMapping : Profile
{
    /// <summary>Initializes a new instance of the <see cref="MpsMapping"/> class.</summary>
    public MpsMapping()
    {
        _ = CreateMap<MpsPlanningHorizon, MpsHorizonDto>()
            .ForMember(d => d.SchedulesCount, o => o.Ignore());
        _ = CreateMap<MpsItemSchedule, MpsScheduleDto>()
            .ForMember(d => d.WarehouseName, o => o.Ignore())
            .ForMember(d => d.ItemCode, o => o.Ignore())
            .ForMember(d => d.ItemName, o => o.Ignore())
            .ForMember(d => d.Uom, o => o.Ignore());
        _ = CreateMap<MpsTimeBucket, MpsBucketDto>();
    }
}
