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
