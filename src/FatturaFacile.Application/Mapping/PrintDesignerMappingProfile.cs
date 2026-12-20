// <copyright file="PrintDesignerMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the print designer entities.</summary>
public sealed class PrintDesignerMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="PrintDesignerMappingProfile"/> class.</summary>
    public PrintDesignerMappingProfile()
    {
        _ = CreateMap<PrintDocumentTemplate, PrintTemplateSummaryDto>()
            .ForMember(d => d.IsSystem, o => o.MapFrom(s => s.IsReadOnly));
        _ = CreateMap<PrintDocumentTemplate, PrintTemplateDetailDto>()
            .ForMember(d => d.IsSystem, o => o.MapFrom(s => s.IsReadOnly))
            .ForMember(d => d.LayoutSchemaJson, o => o.MapFrom(s => PrintTemplateJson.Read(s.LayoutSchemaJson)))
            .ForMember(d => d.Compliance, o => o.Ignore())
            .ForMember(d => d.ProtectedZones, o => o.Ignore())
            .ForMember(d => d.Versions, o => o.Ignore())
            .ForMember(d => d.BindingFields, o => o.Ignore());
        _ = CreateMap<ProtectedRegulatoryZone, PrintTemplateZoneDto>()
            .ForMember(d => d.LockedDimensionsMm, o => o.MapFrom(s => PrintTemplateJson.Read(s.LockedDimensionsMm)));
        _ = CreateMap<PrintDocumentTemplateVersion, PrintTemplateVersionDto>()
            .ForMember(d => d.Diff, o => o.Ignore());
        _ = CreateMap<PrintDocumentTemplateVersion, PrintTemplateVersionDetailDto>()
            .ForMember(d => d.Diff, o => o.Ignore())
            .ForMember(d => d.LayoutSchemaJson, o => o.MapFrom(s => PrintTemplateJson.Read(s.LayoutSchemaJson)))
            .ForMember(d => d.ProtectedZonesSnapshotJson, o => o.MapFrom(s => PrintTemplateJson.ReadOptional(s.ProtectedZonesSnapshotJson)))
            .ForMember(d => d.GeometrySnapshotJson, o => o.MapFrom(s => PrintTemplateJson.ReadOptional(s.GeometrySnapshotJson)));
        _ = CreateMap<TemplateDataBindingField, PrintBindingFieldDto>()
            .ForMember(d => d.LocalizedFormatRule, o => o.MapFrom(s => PrintTemplateJson.ReadOptional(s.LocalizedFormatRuleJson)));
        _ = CreateMap<TenantLetterheadProfile, PrintLetterheadProfileDto>()
            .ForMember(d => d.HeaderHtmlJson, o => o.MapFrom(s => PrintTemplateJson.ReadOptional(s.HeaderHtmlJson)))
            .ForMember(d => d.FooterHtmlJson, o => o.MapFrom(s => PrintTemplateJson.ReadOptional(s.FooterHtmlJson)));
    }
}
