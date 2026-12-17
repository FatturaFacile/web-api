// <copyright file="ProductionMasterDataMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.EngineeringChanges;
using FatturaFacile.Application.ProductionMasterData.Items;
using FatturaFacile.Application.ProductionMasterData.Machines;
using FatturaFacile.Application.ProductionMasterData.Routings;
using FatturaFacile.Application.ProductionMasterData.WorkCenters;
using FatturaFacile.Application.ProductionMasterData.WorkingCalendars;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the production master data.</summary>
public sealed class ProductionMasterDataMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ProductionMasterDataMappingProfile"/> class.</summary>
    public ProductionMasterDataMappingProfile()
    {
        _ = CreateMap<ManufacturingItem, ItemDto>()
            .ForMember(d => d.ProcurementType, o => o.MapFrom(s => s.EffectiveProcurementType));
        _ = CreateMap<ManufacturingWorkCenter, WorkCenterDto>()
            .ForMember(d => d.Shifts, o => o.Ignore());
        _ = CreateMap<ManufacturingWorkCenterShift, WorkCenterShiftDto>();
        _ = CreateMap<ManufacturingWorkingCalendar, WorkingCalendarDto>()
            .ForMember(d => d.Shifts, o => o.Ignore())
            .ForMember(d => d.Closures, o => o.Ignore());
        _ = CreateMap<ManufacturingCalendarShift, CalendarShiftDto>()
            .ForCtorParam(nameof(CalendarShiftDto.StartTime), o => o.MapFrom(s => s.StartTime.ToString("HH:mm", CultureInfo.InvariantCulture)))
            .ForCtorParam(nameof(CalendarShiftDto.EndTime), o => o.MapFrom(s => s.EndTime.ToString("HH:mm", CultureInfo.InvariantCulture)));
        _ = CreateMap<ManufacturingCalendarClosure, CalendarClosureDto>();
        _ = CreateMap<ManufacturingMachine, MachineDto>()
            .ForMember(d => d.FixedAssetId, o => o.MapFrom(s => s.AssetId))
            .ForMember(d => d.HasTelemetryEndpointKey, o => o.MapFrom(s => s.TelemetryKeyHash != null))
            .ForMember(d => d.MesProfile, o => o.MapFrom(s => Json(s.MesProfile)));
        _ = CreateMap<ManufacturingRoutingStepComponent, RoutingStepComponentDto>();
        _ = CreateMap<ManufacturingOperation, RoutingOperationDto>()
            .ForMember(d => d.BomComponents, o => o.Ignore());
        _ = CreateMap<ManufacturingRouting, RoutingDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId))
            .ForMember(d => d.ItemCode, o => o.Ignore())
            .ForMember(d => d.ItemName, o => o.Ignore())
            .ForMember(d => d.OperationsCount, o => o.Ignore())
            .ForMember(d => d.Operations, o => o.Ignore());
        _ = CreateMap<BillOfMaterialsComponent, BomComponentDto>()
            .ForMember(d => d.ComponentItemCode, o => o.Ignore());
        _ = CreateMap<ManufacturingBomCoProduct, BomCoProductDto>();
        _ = CreateMap<ManufacturingEngineeringChange, EngineeringChangeDto>()
            .ForMember(d => d.ChangePayload, o => o.Ignore())
            .ForMember(d => d.DiffPayload, o => o.Ignore());
        _ = CreateMap<BillOfMaterials, BomDto>()
            .ForMember(d => d.CoProducts, o => o.Ignore())
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId))
            .ForMember(d => d.ItemCode, o => o.Ignore())
            .ForMember(d => d.ItemName, o => o.Ignore())
            .ForMember(d => d.ComponentsCount, o => o.Ignore())
            .ForMember(d => d.Components, o => o.Ignore());
    }

    private static JsonElement? Json(string? value) => value is null ? null : JsonSerializer.Deserialize<JsonElement>(value);
}
