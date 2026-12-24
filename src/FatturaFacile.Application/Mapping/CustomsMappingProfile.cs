// <copyright file="CustomsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Customs;
using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the entities of customs.</summary>
public sealed class CustomsMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="CustomsMappingProfile"/> class.</summary>
    public CustomsMappingProfile()
    {
        _ = CreateMap<CustomsSettings, CustomsSettingsDto>();
        _ = CreateMap<CustomsMasterRecord, CustomsMasterRecordDto>()
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<CustomsDeclaration, CustomsDeclarationDto>()
            .ForMember(d => d.WorkflowStage, o => o.MapFrom(s => CustomsWorkflowStages.Resolve(s.Status, hasAssessmentDecision: false)))
            .ForMember(d => d.ContainerNumbers, o => o.MapFrom(s => CustomsJson.Read<string>(s.ContainerNumbers)))
            .ForMember(d => d.Items, o => o.Ignore())
            .ForMember(d => d.Invoices, o => o.Ignore());
        _ = CreateMap<CustomsDeclarationItem, CustomsDeclarationItemDto>()
            .ForMember(d => d.ProducedDocuments, o => o.MapFrom(s => CustomsJson.Read<CustomsProducedDocument>(s.ProducedDocuments)));
        _ = CreateMap<CustomsTariffGroup, CustomsTariffHistoryDto>()
            .ForMember(d => d.LastItemId, o => o.Ignore());
    }
}
