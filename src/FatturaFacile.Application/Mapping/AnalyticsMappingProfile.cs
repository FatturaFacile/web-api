// <copyright file="AnalyticsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Analytics;
using FatturaFacile.Application.Analytics.Designer;
using FatturaFacile.Domain.Analytics;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps saved analytics reports.</summary>
public sealed class AnalyticsMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="AnalyticsMappingProfile"/> class.</summary>
    public AnalyticsMappingProfile()
    {
        _ = CreateMap<ReportDefinition, ReportDefinitionDto>()
            .ForMember(d => d.Kpis, o => o.MapFrom((s, _) => ReportKpis.Read(s.KpisJson)))
            .ForMember(d => d.IsOwner, o => o.Ignore());
        _ = CreateMap<DesignedReport, DesignedReportDto>()
            .ForMember(d => d.Spec, o => o.MapFrom((s, _) => Json(s.SpecJson)))
            .ForMember(d => d.Pivot, o => o.MapFrom((s, _) => Json(s.PivotJson)))
            .ForMember(d => d.CalculatedFields, o => o.MapFrom((s, _) => Json(s.CalculatedFieldsJson)))
            .ForMember(d => d.ConditionalFormatting, o => o.MapFrom((s, _) => Json(s.FormattingJson)))
            .ForMember(d => d.ChartConfig, o => o.MapFrom((s, _) => Json(s.ChartJson)))
            .ForMember(d => d.SharedRoleIds, o => o.MapFrom((s, _) => JsonSerializer.Deserialize<string[]>(s.SharedRoleIdsJson) ?? []))
            .ForMember(d => d.SharedWith, o => o.Ignore())
            .ForMember(d => d.IsOwner, o => o.Ignore());
    }

    private static JsonElement? Json(string? text)
    {
        if (text is null)
        {
            return null;
        }

        using var document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }
}
