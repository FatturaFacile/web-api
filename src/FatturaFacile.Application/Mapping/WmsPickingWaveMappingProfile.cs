// <copyright file="WmsPickingWaveMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Wms.PickingWaves;
using FatturaFacile.Application.Wms.Scanning.Sync;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// Maps picking waves and offline events.
/// </summary>
public sealed class WmsPickingWaveMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WmsPickingWaveMappingProfile"/> class.
    /// </summary>
    public WmsPickingWaveMappingProfile()
    {
        _ = CreateMap<PickingWave, PickingWaveDto>()
            .ForMember(d => d.UnitsPicked, o => o.Ignore())
            .ForMember(d => d.Warehouse, o => o.Ignore())
            .ForMember(d => d.CartCode, o => o.Ignore())
            .ForMember(d => d.Orders, o => o.Ignore())
            .ForMember(d => d.Tasks, o => o.Ignore())
            .ForMember(d => d.Locations, o => o.Ignore());
        _ = CreateMap<PickingTaskLine, PickingWaveLineDto>()
            .ForMember(d => d.Sku, o => o.Ignore())
            .ForMember(d => d.Name, o => o.Ignore())
            .ForMember(d => d.LotNumber, o => o.Ignore())
            .ForMember(d => d.BinCode, o => o.Ignore())
            .ForMember(d => d.Allocations, o => o.Ignore());
        _ = CreateMap<WmsScanSyncLog, ScanSyncLogDto>();
    }
}
