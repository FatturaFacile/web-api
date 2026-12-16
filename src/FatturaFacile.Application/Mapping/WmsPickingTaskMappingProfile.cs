// <copyright file="WmsPickingTaskMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Wms.PickingTasks;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// Maps pick tasks and their stops.
/// </summary>
public sealed class WmsPickingTaskMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WmsPickingTaskMappingProfile"/> class.
    /// </summary>
    public WmsPickingTaskMappingProfile()
    {
        _ = CreateMap<PickingTask, PickingTaskDto>()
            .ForMember(d => d.Wave, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore());
        _ = CreateMap<PickingTaskLine, PickingTaskLineDto>()
            .ForMember(d => d.Location, o => o.Ignore())
            .ForMember(d => d.Bin, o => o.Ignore())
            .ForMember(d => d.Item, o => o.Ignore())
            .ForMember(d => d.TargetSlot, o => o.Ignore())
            .ForMember(d => d.Allocations, o => o.Ignore());
    }
}
