// <copyright file="AssetManagementMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Alerts;
using FatturaFacile.Application.AssetManagement.Allocations;
using FatturaFacile.Application.AssetManagement.Assets;
using FatturaFacile.Application.AssetManagement.Assignments;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Categories;
using FatturaFacile.Application.AssetManagement.Classes;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.AssetManagement.Components;
using FatturaFacile.Application.AssetManagement.Custody;
using FatturaFacile.Application.AssetManagement.Depreciation;
using FatturaFacile.Application.AssetManagement.FiscalRates;
using FatturaFacile.Application.AssetManagement.Lifecycle;
using FatturaFacile.Application.AssetManagement.Locations;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.AssetManagement.Meters;
using FatturaFacile.Application.AssetManagement.Runs;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the asset management module.</summary>
public sealed class AssetManagementMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="AssetManagementMappingProfile"/> class.</summary>
    public AssetManagementMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<AssetCategory, AssetCategoryDto>()
            .ForMember(d => d.StatutoryRatePercent, o => o.MapFrom(s => AssetFormat.Rate(s.StatutoryRatePercent, 2)))
            .ForMember(d => d.SalvageValuePercent, o => o.MapFrom(s => AssetFormat.Rate(s.SalvageValuePercent, 2)))
            .ForMember(d => d.DecliningBalanceFactor, o => o.MapFrom(s => AssetFormat.OptionalRate(s.DecliningBalanceFactor, 4)))
            .ForMember(d => d.FiscalRatePercent, o => o.MapFrom(s => AssetFormat.OptionalRate(s.FiscalRatePercent, 4)))
            .ForMember(d => d.Translations, o => o.MapFrom(s => AssetFormat.Json(s.TranslationsJson)));
        _ = CreateMap<AssetClass, AssetClassDto>();
        _ = CreateMap<AssetLocation, AssetLocationDto>();
        _ = CreateMap<FiscalDepreciationRate, FiscalRateDto>()
            .ForMember(d => d.LocalizedCategoryName, o => o.Ignore())
            .ForMember(d => d.DecliningRatePercent, o => o.MapFrom(s => AssetFormat.OptionalRate(s.DecliningRatePercent, 4)))
            .ForMember(d => d.LinearRatePercent, o => o.MapFrom(s => AssetFormat.OptionalRate(s.LinearRatePercent, 4)))
            .ForMember(d => d.ImmediateExpensingThreshold, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.ImmediateExpensingThreshold)))
            .ForMember(d => d.Translations, o => o.MapFrom(s => AssetFormat.Json(s.TranslationsJson)));
        _ = CreateMap<ManagedAsset, ManagedAssetDto>()
            .ForMember(d => d.AcquisitionCost, o => o.MapFrom(s => AssetFormat.Money(s.AcquisitionCost)))
            .ForMember(d => d.CapitalizedCost, o => o.MapFrom(s => AssetFormat.Money(s.CapitalizedCost)))
            .ForMember(d => d.SalvageValue, o => o.MapFrom(s => AssetFormat.Money(s.SalvageValue)))
            .ForMember(d => d.DepreciableBase, o => o.MapFrom(s => AssetFormat.Money(s.DepreciableBase)))
            .ForMember(d => d.AccumulatedDepreciation, o => o.MapFrom(s => AssetFormat.Money(s.AccumulatedDepreciation)))
            .ForMember(d => d.ImpairmentLossTotal, o => o.MapFrom(s => AssetFormat.Money(s.ImpairmentLossTotal)))
            .ForMember(d => d.RevaluationSurplusTotal, o => o.MapFrom(s => AssetFormat.Money(s.RevaluationSurplusTotal)))
            .ForMember(d => d.CarryingAmount, o => o.MapFrom(s => AssetFormat.Money(s.CarryingAmount)))
            .ForMember(d => d.ReplacementCost, o => o.MapFrom(s => AssetFormat.Money(s.ReplacementCost)))
            .ForMember(d => d.DepreciationRatePercent, o => o.MapFrom(s => AssetFormat.Rate(s.DepreciationRatePercent, 2)))
            .ForMember(d => d.DecliningBalanceFactor, o => o.MapFrom(s => AssetFormat.OptionalRate(s.DecliningBalanceFactor, 4)))
            .ForMember(d => d.TotalExpectedUnits, o => o.MapFrom(s => AssetFormat.Money(s.TotalExpectedUnits)))
            .ForMember(d => d.ConsumedUnits, o => o.MapFrom(s => AssetFormat.Money(s.ConsumedUnits)))
            .ForMember(d => d.IncentiveRatePercent, o => o.MapFrom(s => AssetFormat.OptionalRate(s.IncentiveRatePercent, 4)))
            .ForMember(d => d.IncentiveTaxCreditTotal, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.IncentiveTaxCreditTotal)))
            .ForMember(d => d.IncentiveExtraDeductionBase, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.IncentiveExtraDeductionBase)))
            .ForMember(d => d.InsuredValue, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.InsuredValue)))
            .ForMember(d => d.Specifications, o => o.MapFrom(s => AssetFormat.Json(s.SpecificationsJson)));
        _ = CreateMap<AssetBook, AssetBookDto>()
            .ForMember(d => d.UsefulLifeMonths, o => o.MapFrom(s => (int?)s.UsefulLifeMonths))
            .ForMember(d => d.RatePercent, o => o.MapFrom(s => AssetFormat.OptionalRate(s.RatePercent, 4)))
            .ForMember(d => d.DecliningBalanceFactor, o => o.MapFrom(s => AssetFormat.OptionalRate(s.DecliningBalanceFactor, 4)))
            .ForMember(d => d.Cost, o => o.MapFrom(s => AssetFormat.Money(s.Cost)))
            .ForMember(d => d.SalvageValue, o => o.MapFrom(s => AssetFormat.Money(s.SalvageValue)))
            .ForMember(d => d.DepreciableBase, o => o.MapFrom(s => AssetFormat.Money(s.DepreciableBase)))
            .ForMember(d => d.AccumulatedDepreciation, o => o.MapFrom(s => AssetFormat.Money(s.AccumulatedDepreciation)))
            .ForMember(d => d.NetBookValue, o => o.MapFrom(s => AssetFormat.Money(s.NetBookValue)))
            .ForMember(d => d.TotalExpectedUnits, o => o.MapFrom(s => AssetFormat.Money(s.TotalExpectedUnits)))
            .ForMember(d => d.ConsumedUnits, o => o.MapFrom(s => AssetFormat.Money(s.ConsumedUnits)))
            .ForMember(d => d.ProMemoriaValue, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.ProMemoriaValue)))
            .ForMember(d => d.ImpairmentLossTotal, o => o.MapFrom(s => AssetFormat.Money(s.ImpairmentLossTotal)));
        _ = CreateMap<DepreciationSchedule, DepreciationScheduleDto>()
            .ForMember(d => d.OpeningBookValue, o => o.MapFrom(s => AssetFormat.Money(s.OpeningBookValue)))
            .ForMember(d => d.DepreciationAmount, o => o.MapFrom(s => AssetFormat.Money(s.DepreciationAmount)))
            .ForMember(d => d.ClosingBookValue, o => o.MapFrom(s => AssetFormat.Money(s.ClosingBookValue)))
            .ForMember(d => d.AccumulatedDepreciation, o => o.MapFrom(s => AssetFormat.Money(s.AccumulatedDepreciation)))
            .ForMember(d => d.UnitsProduced, o => o.MapFrom(s => AssetFormat.Money(s.UnitsProduced)));
        _ = CreateMap<AssetTransfer, AssetTransferDto>();
        _ = CreateMap<AssetComponent, AssetComponentDto>()
            .ForMember(d => d.CostAllocation, o => o.MapFrom(s => AssetFormat.Money(s.CostAllocation)))
            .ForMember(d => d.UsefulLifeMonths, o => o.MapFrom(s => (int?)s.UsefulLifeMonths));
        _ = CreateMap<AssetCustodian, AssetCustodianDto>();
        _ = CreateMap<AssetAssignment, AssetAssignmentDto>();
        _ = CreateMap<ProjectAssetAllocation, ProjectAssetAllocationDto>()
            .ForMember(d => d.HourlyRate, o => o.MapFrom(s => AssetFormat.Money(s.HourlyRate)))
            .ForMember(d => d.DailyRate, o => o.MapFrom(s => AssetFormat.Money(s.DailyRate)))
            .ForMember(d => d.UtilizedHours, o => o.MapFrom(s => AssetFormat.Money(s.UtilizedHours)))
            .ForMember(d => d.UtilizedDays, o => o.MapFrom(s => AssetFormat.Money(s.UtilizedDays)))
            .ForMember(d => d.AttributedCost, o => o.MapFrom(s => AssetFormat.Money(s.AttributedCost)));
        _ = CreateMap<AssetMeterReading, AssetMeterReadingDto>()
            .ForMember(d => d.ReadingValue, o => o.MapFrom(s => AssetFormat.Money(s.ReadingValue)));
        _ = CreateMap<DepreciationRun, DepreciationRunDto>()
            .ForMember(d => d.TotalDepreciationAmount, o => o.MapFrom(s => AssetFormat.Money(s.TotalDepreciationAmount)))
            .ForMember(d => d.SummaryMetrics, o => o.MapFrom(s => AssetFormat.Json(s.SummaryMetricsJson)));
        _ = CreateMap<AssetValuation, AssetValuationDto>()
            .ForMember(d => d.CarryingAmountBefore, o => o.MapFrom(s => AssetFormat.Money(s.CarryingAmountBefore)))
            .ForMember(d => d.FairValue, o => o.MapFrom(s => AssetFormat.Money(s.FairValue)))
            .ForMember(d => d.ValueInUse, o => o.MapFrom(s => AssetFormat.Money(s.ValueInUse)))
            .ForMember(d => d.RecoverableAmount, o => o.MapFrom(s => AssetFormat.Money(s.RecoverableAmount)))
            .ForMember(d => d.AdjustmentAmount, o => o.MapFrom(s => AssetFormat.Money(s.AdjustmentAmount)))
            .ForMember(d => d.RevaluationReserveDelta, o => o.MapFrom(s => AssetFormat.Money(s.RevaluationReserveDelta)))
            .ForMember(d => d.ImpairmentLossAmount, o => o.MapFrom(s => AssetFormat.Money(s.ImpairmentLossAmount)))
            .ForMember(d => d.CarryingAmountAfter, o => o.MapFrom(s => AssetFormat.Money(s.CarryingAmountAfter)));
        _ = CreateMap<AssetImprovement, AssetImprovementDto>()
            .ForMember(d => d.Amount, o => o.MapFrom(s => AssetFormat.Money(s.Amount)));
        _ = CreateMap<AssetDisposal, AssetDisposalDto>()
            .ForMember(d => d.DisposedPercentage, o => o.MapFrom(s => AssetFormat.Rate(s.DisposedPercentage, 4)))
            .ForMember(d => d.AssetCostAtDisposal, o => o.MapFrom(s => AssetFormat.Money(s.AssetCostAtDisposal)))
            .ForMember(d => d.AccumulatedDepreciationAtDisposal, o => o.MapFrom(s => AssetFormat.Money(s.AccumulatedDepreciationAtDisposal)))
            .ForMember(d => d.CarryingAmountAtDisposal, o => o.MapFrom(s => AssetFormat.Money(s.CarryingAmountAtDisposal)))
            .ForMember(d => d.ProceedsAmount, o => o.MapFrom(s => AssetFormat.Money(s.ProceedsAmount)))
            .ForMember(d => d.DisposalCosts, o => o.MapFrom(s => AssetFormat.Money(s.DisposalCosts)))
            .ForMember(d => d.GainLossAmount, o => o.MapFrom(s => AssetFormat.Money(s.GainLossAmount)))
            .ForMember(d => d.FiscalCarryingAmountAtDisposal, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.FiscalCarryingAmountAtDisposal)))
            .ForMember(d => d.FiscalGainLossAmount, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.FiscalGainLossAmount)));
        _ = CreateMap<MaintenancePlan, MaintenancePlanDto>()
            .ForMember(d => d.FrequencyDays, o => o.MapFrom(s => (int?)s.FrequencyDays))
            .ForMember(d => d.LeadTimeDays, o => o.MapFrom(s => (int?)s.LeadTimeDays))
            .ForMember(d => d.MeterIntervalUnits, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.MeterIntervalUnits)))
            .ForMember(d => d.LastMeterReading, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.LastMeterReading)))
            .ForMember(d => d.NextDueMeter, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.NextDueMeter)))
            .ForMember(d => d.EstimatedDurationHours, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.EstimatedDurationHours)))
            .ForMember(d => d.EstimatedCost, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.EstimatedCost)))
            .ForMember(d => d.Checklist, o => o.MapFrom(s => AssetFormat.Json(s.ChecklistJson)));
        _ = CreateMap<MaintenanceWorkOrder, MaintenanceWorkOrderDto>()
            .ForMember(d => d.DowntimeHours, o => o.MapFrom(s => AssetFormat.Money(s.DowntimeHours)))
            .ForMember(d => d.EstimatedCost, o => o.MapFrom(s => AssetFormat.Money(s.EstimatedCost)))
            .ForMember(d => d.LaborCost, o => o.MapFrom(s => AssetFormat.Money(s.LaborCost)))
            .ForMember(d => d.PartsCost, o => o.MapFrom(s => AssetFormat.Money(s.PartsCost)))
            .ForMember(d => d.ExternalServiceCost, o => o.MapFrom(s => AssetFormat.Money(s.ExternalServiceCost)))
            .ForMember(d => d.TotalCost, o => o.MapFrom(s => AssetFormat.Money(s.TotalCost)))
            .ForMember(d => d.MeterReadingAtCompletion, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.MeterReadingAtCompletion)));
        _ = CreateMap<MaintenanceWorkOrder, MaintenanceWorkOrderDetailDto>()
            .IncludeBase<MaintenanceWorkOrder, MaintenanceWorkOrderDto>()
            .ForMember(d => d.Parts, o => o.Ignore());
        _ = CreateMap<WorkOrderPart, WorkOrderPartDto>()
            .ForMember(d => d.Quantity, o => o.MapFrom(s => AssetFormat.Rate(s.Quantity, 4)))
            .ForMember(d => d.UnitCost, o => o.MapFrom(s => AssetFormat.Rate(s.UnitCost, 4)))
            .ForMember(d => d.TotalCost, o => o.MapFrom(s => AssetFormat.Money(s.TotalCost)));
        _ = CreateMap<ManagedAsset, ExpiringCoverageDto>()
            .ForMember(d => d.AssetId, o => o.MapFrom(s => s.Id));
    }
}
