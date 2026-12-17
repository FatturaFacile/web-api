// <copyright file="BudgetingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Budgeting.Actuals;
using FatturaFacile.Application.Budgeting.Audit;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Drivers;
using FatturaFacile.Application.Budgeting.Exchange;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Application.Budgeting.Settings;
using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Domain.Budgeting;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the budgeting module.</summary>
public sealed class BudgetingMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="BudgetingMappingProfile"/> class.</summary>
    public BudgetingMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<BudgetVersion, BudgetVersionDto>()
            .ForMember(d => d.IsFormal, o => o.MapFrom(s => BudgetVersionRules.IsFormal(s.VersionType)))
            .ForMember(d => d.SeasonalWeights, o => o.MapFrom((s, _) => BudgetNumbers.ReadList(s.SeasonalWeightsJson)))
            .ForMember(d => d.LinesCount, o => o.Ignore())
            .ForMember(d => d.DriversCount, o => o.Ignore())
            .ForMember(d => d.TotalAmount, o => o.Ignore())
            .ForMember(d => d.Approvals, o => o.Ignore());
        _ = CreateMap<BudgetApproval, BudgetApprovalDto>();
        _ = CreateMap<BudgetDriver, BudgetDriverDto>()
            .ForMember(d => d.Quantity, o => o.MapFrom(s => BudgetNumbers.Quantity(s.Quantity)))
            .ForMember(d => d.Rate, o => o.MapFrom(s => BudgetNumbers.Price(s.Rate)))
            .ForMember(d => d.TotalAmount, o => o.MapFrom(s => BudgetNumbers.Amount(BudgetNumbers.Round(s.Quantity * s.Rate, 2))))
            .ForMember(d => d.Percentages, o => o.MapFrom((s, _) => BudgetNumbers.ReadList(s.PercentagesJson)));
        _ = CreateMap<BudgetAuditEvent, BudgetAuditEventDto>()
            .ForMember(d => d.Payload, o => o.MapFrom((s, _) => s.PayloadJson is null ? (JsonElement?)null : JsonElement.Parse(s.PayloadJson)));
        _ = CreateMap<SpendAvailability, BudgetAvailabilityDto>()
            .ForCtorParam(nameof(BudgetAvailabilityDto.Budget), o => o.MapFrom(s => BudgetNumbers.Amount(s.Budget)))
            .ForCtorParam(nameof(BudgetAvailabilityDto.Actual), o => o.MapFrom(s => BudgetNumbers.Amount(s.Actual)))
            .ForCtorParam(nameof(BudgetAvailabilityDto.Committed), o => o.MapFrom(s => BudgetNumbers.Amount(s.Committed)))
            .ForCtorParam(nameof(BudgetAvailabilityDto.Available), o => o.MapFrom(s => BudgetNumbers.Amount(s.Available)))
            .ForCtorParam(nameof(BudgetAvailabilityDto.UtilizationPercent), o => o.MapFrom((s, _) => s.UtilizationPercent is { } percent ? BudgetNumbers.Amount(percent) : null));
        _ = CreateMap<SpendDecision, BudgetSpendDecisionDto>()
            .ForCtorParam(nameof(BudgetSpendDecisionDto.Requested), o => o.MapFrom(s => BudgetNumbers.Amount(s.Requested)))
            .ForCtorParam(nameof(BudgetSpendDecisionDto.Shortfall), o => o.MapFrom(s => BudgetNumbers.Amount(s.Shortfall)));
        _ = CreateMap<BudgetCommitment, BudgetCommitmentDto>()
            .ForMember(d => d.Amount, o => o.MapFrom(s => BudgetNumbers.Amount(s.Amount)))
            .ForMember(d => d.ConsumedAmount, o => o.MapFrom(s => BudgetNumbers.Amount(s.ConsumedAmount)))
            .ForMember(d => d.ReleasedAmount, o => o.MapFrom(s => BudgetNumbers.Amount(s.ReleasedAmount)))
            .ForMember(d => d.OpenAmount, o => o.MapFrom(s => BudgetNumbers.Amount(s.OpenAmount)));
        _ = CreateMap<BudgetSpendCheck, BudgetSpendCheckDto>()
            .ForMember(d => d.BudgetAmount, o => o.MapFrom(s => BudgetNumbers.Amount(s.BudgetAmount)))
            .ForMember(d => d.ActualAmount, o => o.MapFrom(s => BudgetNumbers.Amount(s.ActualAmount)))
            .ForMember(d => d.CommittedAmount, o => o.MapFrom(s => BudgetNumbers.Amount(s.CommittedAmount)))
            .ForMember(d => d.RequestedAmount, o => o.MapFrom(s => BudgetNumbers.Amount(s.RequestedAmount)))
            .ForMember(d => d.AvailableAmount, o => o.MapFrom(s => BudgetNumbers.Amount(s.AvailableAmount)))
            .ForMember(d => d.ProjectedPercent, o => o.MapFrom((s, _) => s.ProjectedPercent is { } percent ? BudgetNumbers.Amount(percent) : null));
        _ = CreateMap<BudgetSpendRule, BudgetSpendRuleDto>()
            .ForMember(d => d.ThresholdPercent, o => o.MapFrom(s => BudgetNumbers.Amount(s.ThresholdPercent)))
            .ForMember(d => d.DocumentTypes, o => o.MapFrom((s, _) => s.DocumentTypes.Split(',', StringSplitOptions.RemoveEmptyEntries)))
            .ForMember(d => d.Stages, o => o.MapFrom((s, _) => s.Stages.Split(',', StringSplitOptions.RemoveEmptyEntries)));
        _ = CreateMap<BudgetOverride, BudgetOverrideDto>()
            .ForMember(d => d.RequestedAmount, o => o.MapFrom(s => BudgetNumbers.Amount(s.RequestedAmount)))
            .ForMember(d => d.ShortfallAmount, o => o.MapFrom(s => BudgetNumbers.Amount(s.ShortfallAmount)))
            .ForMember(d => d.ApprovedAmount, o => o.MapFrom((s, _) => s.ApprovedAmount is { } amount ? BudgetNumbers.Amount(amount) : null))
            .ForMember(d => d.ConsumedAmount, o => o.MapFrom(s => BudgetNumbers.Amount(s.ConsumedAmount)))
            .ForMember(d => d.RemainingAmount, o => o.Ignore())
            .ForMember(d => d.IsExpired, o => o.Ignore());
        _ = CreateMap<BudgetSetting, BudgetSettingsDto>()
            .ForMember(d => d.AmberThresholdPercent, o => o.MapFrom(s => BudgetNumbers.Amount(s.AmberThresholdPercent)))
            .ForMember(d => d.RedThresholdPercent, o => o.MapFrom(s => BudgetNumbers.Amount(s.RedThresholdPercent)));
        _ = CreateMap<BudgetActualVolume, BudgetActualVolumeDto>()
            .ForMember(d => d.Quantity, o => o.MapFrom(s => BudgetNumbers.Quantity(s.Quantity)));
        _ = CreateMap<BudgetImport, BudgetImportDto>()
            .ForMember(d => d.Errors, o => o.MapFrom((s, _) => s.ErrorsJson is null ? [] : JsonSerializer.Deserialize<BudgetImportErrorDto[]>(s.ErrorsJson) ?? []));
        _ = CreateMap<BudgetLine, BudgetLineDto>()
            .ForMember(d => d.Amount, o => o.MapFrom(s => BudgetNumbers.Amount(s.Amount)))
            .ForMember(d => d.Quantity, o => o.MapFrom((s, _) => BudgetNumbers.Quantity(s.Quantity)))
            .ForMember(d => d.UnitPrice, o => o.MapFrom((s, _) => BudgetNumbers.Price(s.UnitPrice)));
    }
}
