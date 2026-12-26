// <copyright file="KpiMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.KpiDashboards;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Maps the KPI cockpit entities to their contracts.</summary>
public sealed class KpiMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="KpiMappingProfile"/> class.</summary>
    public KpiMappingProfile()
    {
        _ = CreateMap<KpiDefinition, KpiCatalogEntryDto>()
            .ForCtorParam(nameof(KpiCatalogEntryDto.KpiCode), o => o.MapFrom(s => s.Code))
            .ForCtorParam(nameof(KpiCatalogEntryDto.RoleCode), o => o.MapFrom(s => s.Role))
            .ForCtorParam(nameof(KpiCatalogEntryDto.DescriptionKey), o => o.MapFrom(s => s.TitleKey + "_DESC"));

        _ = CreateMap<KpiDashboard, KpiDashboardDto>()
            .ForCtorParam(nameof(KpiDashboardDto.LayoutGrid), o => o.MapFrom(s => Grid(s)));

        _ = CreateMap<KpiThresholdRule, KpiThresholdRuleDto>()
            .ForCtorParam(nameof(KpiThresholdRuleDto.WarningValue), o => o.MapFrom(s => Boundary(s.WarningValue)))
            .ForCtorParam(nameof(KpiThresholdRuleDto.CriticalValue), o => o.MapFrom(s => Boundary(s.CriticalValue)))
            .ForCtorParam(nameof(KpiThresholdRuleDto.Channels), o => o.MapFrom(s => Channels(s.ChannelsJson)))
            .ForMember(d => d.Channels, o => o.Ignore());

        _ = CreateMap<KpiThresholdAlert, KpiAlertDto>()
            .ForCtorParam(nameof(KpiAlertDto.Channels), o => o.MapFrom(s => Channels(s.ChannelsJson)))
            .ForCtorParam(nameof(KpiAlertDto.DeepLink), o => o.MapFrom(s => DeepLink(s.KpiCode)))
            .ForMember(d => d.Channels, o => o.Ignore())
            .ForMember(d => d.DeepLink, o => o.Ignore());
    }

    /// <summary>The link the mobile apps open: the role cockpit focused on the indicator.</summary>
    /// <param name="code">The indicator.</param>
    /// <returns>The link.</returns>
    public static string DeepLink(string code) => $"fatturafacile://kpi/{KpiCatalogue.Find(code)?.Role}/{code}?drill=1";

    private static KpiGridDto Grid(KpiDashboard dashboard) => new(dashboard.GridColumns, dashboard.GridRowHeight, "vertical");

    private static string? Boundary(decimal? value) => value?.ToString("F4", CultureInfo.InvariantCulture);

    private static List<string> Channels(string json) => JsonSerializer.Deserialize<List<string>>(json) ?? [];
}
