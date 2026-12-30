// <copyright file="DataMigrationMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DataMigration;

namespace FatturaFacile.Application.DataMigration;

/// <summary>The maps of the data migration.</summary>
public sealed class DataMigrationMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="DataMigrationMappingProfile"/> class.</summary>
    public DataMigrationMappingProfile()
    {
        _ = CreateMap<MigrationJob, MigrationJobDto>()
            .ForMember(d => d.LegalEntityId, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.CreatedByUserId, o => o.MapFrom(s => s.UserId))
            .ForMember(d => d.TargetEntities, o => o.MapFrom((s, _) => MigrationJson.Read<List<string>>(s.TargetEntitiesJson)))
            .ForMember(d => d.SourceMetadataJson, o => o.MapFrom((s, _) => MigrationJson.Element(s.MetadataJson)))
            .ForMember(d => d.DryRunSummaryJson, o => o.MapFrom((s, _) => MigrationJson.Element(s.DryRunSummaryJson)))
            .ForMember(d => d.RollbackManifestJson, o => o.MapFrom((s, _) => MigrationJson.Element(s.ManifestJson)));
        _ = CreateMap<MigrationStagingRow, MigrationStagingRowDto>()
            .ForMember(d => d.RawPayloadJson, o => o.MapFrom((s, _) => MigrationJson.Element(s.RawJson)))
            .ForMember(d => d.MappedPayloadJson, o => o.MapFrom((s, _) => MigrationJson.Element(s.MappedJson)));
        _ = CreateMap<MigrationValidationError, MigrationValidationErrorDto>()
            .ForMember(d => d.MessageKey, o => o.MapFrom(s => "dataMigration.error." + s.ErrorCode));
        _ = CreateMap<MigrationMappingTemplate, MigrationTemplateDto>()
            .ForMember(d => d.ColumnMappingsJson, o => o.MapFrom((s, _) => MigrationJson.Element(s.ColumnMappingsJson)))
            .ForMember(d => d.ValueTransformationsJson, o => o.MapFrom((s, _) => MigrationJson.Element(s.TransformationsJson)))
            .ForMember(d => d.IsSystemPreset, o => o.MapFrom(_ => false));
    }
}
