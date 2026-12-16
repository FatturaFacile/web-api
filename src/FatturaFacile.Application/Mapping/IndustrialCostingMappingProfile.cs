// <copyright file="IndustrialCostingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.IndustrialCosting.Abc;
using FatturaFacile.Application.IndustrialCosting.CostCenters;
using FatturaFacile.Application.IndustrialCosting.Drivers;
using FatturaFacile.Application.IndustrialCosting.Matrix;
using FatturaFacile.Application.IndustrialCosting.Runs;
using FatturaFacile.Application.IndustrialCosting.Wip;
using FatturaFacile.Domain.IndustrialCosting;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the industrial cost accounting.</summary>
public sealed class IndustrialCostingMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="IndustrialCostingMappingProfile"/> class.</summary>
    public IndustrialCostingMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<IndustrialCostCenter, IndustrialCostCenterDto>();
        _ = CreateMap<CostAllocationDriver, AllocationDriverDto>()
            .ForMember(d => d.IsGlobal, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<DriverMatrixCell, DriverMatrixCellDto>();
        _ = CreateMap<CostCenterPeriodResult, PeriodResultDto>()
            .ForMember(d => d.CostCenter, o => o.Ignore());
        _ = CreateMap<IndustrialAllocationRun, AllocationRunDto>()
            .ForMember(d => d.StepDownAllocations, o => o.MapFrom((s, _) => RunJson.Read<StepDownAuditDto>(s.StepDownAllocationsJson)))
            .ForMember(d => d.KalkulatorischeAdjustments, o => o.MapFrom((s, _) => RunJson.Read<IReadOnlyList<ImputedAdjustmentDto>>(s.ImputedAdjustmentsJson)))
            .ForMember(d => d.AnalyticalJournalEntriesCount, o => o.MapFrom((s, _) => RunJson.ReadList<AnalyticalPostingDto>(s.JournalEntriesJson).Count))
            .ForMember(d => d.Results, o => o.Ignore());
        _ = CreateMap<AbcActivityPool, ActivityPoolDto>();
        _ = CreateMap<AbcProductCostCalculation, AbcCalculationDto>()
            .ForMember(d => d.AbcIndirectActivities, o => o.MapFrom((s, _) => RunJson.ReadList<AbcActivityCostDto>(s.IndirectActivitiesJson)));
        _ = CreateMap<WipInventoryValuation, WipValuationDto>();
    }
}
