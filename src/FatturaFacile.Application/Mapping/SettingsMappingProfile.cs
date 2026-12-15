// <copyright file="SettingsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Settings.DocumentTemplates;
using FatturaFacile.Application.Settings.TenantSettings;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper profile of the tenant settings features (document templates, tenant settings).
/// </summary>
public sealed class SettingsMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsMappingProfile"/> class.
    /// </summary>
    public SettingsMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<DocumentTemplate, DocumentTemplateDto>();
        _ = CreateMap<Tenant, TenantSettingsDto>()
            .ForMember(dto => dto.Status, options => options.MapFrom(tenant => tenant.Status.ToString().ToLowerInvariant()));
    }
}
