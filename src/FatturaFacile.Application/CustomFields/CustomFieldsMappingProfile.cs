// <copyright file="CustomFieldsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CustomFields.Printing;
using FatturaFacile.Domain.CustomFields;

namespace FatturaFacile.Application.CustomFields;

/// <summary>The maps of the custom fields module.</summary>
public sealed class CustomFieldsMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="CustomFieldsMappingProfile"/> class.</summary>
    public CustomFieldsMappingProfile()
    {
        _ = CreateMap<CustomFieldDefinition, CustomFieldDefinitionDto>()
            .ForMember(d => d.Config, o => o.MapFrom((s, _) => CustomFieldJson.ParseObject(s.ConfigJson)))
            .ForMember(d => d.DefaultValue, o => o.MapFrom((s, _) => CustomFieldJson.Parse(s.DefaultValueJson)))
            .ForMember(d => d.RequiredRule, o => o.MapFrom((s, _) => CustomFieldJson.Parse(s.RequiredRuleJson)))
            .ForMember(d => d.VisibilityRule, o => o.MapFrom((s, _) => CustomFieldJson.Parse(s.VisibilityRuleJson)))
            .ForMember(d => d.ArchivedAt, o => o.MapFrom(s => s.DeletedAt));
        _ = CreateMap<CustomPrintTemplate, PrintTemplateDto>()
            .ForMember(d => d.Margins, o => o.MapFrom((s, _) => CustomFieldJson.ParseObject(s.MarginsJson)))
            .ForMember(d => d.Fonts, o => o.MapFrom((s, _) => CustomFieldJson.ParseObject(s.FontsJson)))
            .ForMember(d => d.Palette, o => o.MapFrom((s, _) => CustomFieldJson.ParseObject(s.PaletteJson)))
            .ForMember(d => d.Blocks, o => o.MapFrom((s, _) => CustomFieldJson.Parse(s.BlocksJson)));
    }
}
