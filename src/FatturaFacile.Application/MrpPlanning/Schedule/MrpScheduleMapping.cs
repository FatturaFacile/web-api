// <copyright file="MrpScheduleMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>Maps the Gantt rows.</summary>
public sealed class MrpScheduleMapping : Profile
{
    /// <summary>Initializes a new instance of the <see cref="MrpScheduleMapping"/> class.</summary>
    public MrpScheduleMapping()
    {
        _ = CreateMap<MrpCapacityBucket, MrpGanttBucketDto>();
        _ = CreateMap<MrpScheduleBlock, MrpGanttBlockDto>()
            .ForMember(d => d.ItemCode, o => o.Ignore())
            .ForMember(d => d.ItemName, o => o.Ignore())
            .ForMember(d => d.ProposalStatus, o => o.Ignore())
            .ForMember(d => d.ExceptionMessages, o => o.Ignore());
    }
}
