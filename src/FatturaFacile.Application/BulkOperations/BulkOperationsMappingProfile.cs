// <copyright file="BulkOperationsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BulkOperations;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The maps of the bulk operations.</summary>
public sealed class BulkOperationsMappingProfile : Profile
{
    private static readonly string[] Finished = [BulkOperationStatuses.Completed, BulkOperationStatuses.Failed, BulkOperationStatuses.RolledBack];

    /// <summary>Initializes a new instance of the <see cref="BulkOperationsMappingProfile"/> class.</summary>
    public BulkOperationsMappingProfile()
    {
        _ = CreateMap<BulkOperation, BulkOperationDto>()
            .ForMember(d => d.ProgressPercent, o => o.MapFrom((s, _) => Progress(s)))
            .ForMember(d => d.HasErrorReport, o => o.MapFrom((s, _) => s.ErrorRows > 0 || Metadata(s).DryRun?.Errors > 0))
            .ForMember(d => d.HasOutputFile, o => o.MapFrom((s, _) => s.OutputPath is not null))
            .ForMember(d => d.CanRollback, o => o.MapFrom((s, _) => BulkOperationRules.CanRollback(s)))
            .ForMember(d => d.IsFinished, o => o.MapFrom((s, _) => Finished.Contains(s.Status, StringComparer.Ordinal)))
            .ForMember(d => d.Options, o => o.MapFrom((s, _) => Metadata(s).Options))
            .ForMember(d => d.Summary, o => o.MapFrom((s, _) => Metadata(s).Summary))
            .ForMember(d => d.DryRun, o => o.MapFrom((s, _) => Metadata(s).DryRun))
            .ForMember(d => d.Export, o => o.MapFrom((s, _) => Metadata(s).Export))
            .ForMember(d => d.Changes, o => o.MapFrom((s, _) => Metadata(s).Changes))
            .ForMember(d => d.Merge, o => o.MapFrom((s, _) => Metadata(s).Merge))
            .ForMember(d => d.User, o => o.Ignore());
        _ = CreateMap<BulkOperation, BulkImportDto>()
            .IncludeBase<BulkOperation, BulkOperationDto>()
            .ForMember(d => d.File, o => o.MapFrom((s, _) => Metadata(s).File))
            .ForMember(d => d.SuggestedMapping, o => o.Ignore());
        _ = CreateMap<BulkDuplicateReview, BulkDuplicateReviewDto>()
            .ForMember(d => d.Payload, o => o.MapFrom((s, _) => BulkJson.Deserialize<BulkReviewPayload>(s.PayloadJson)));
        _ = CreateMap<BulkField, BulkFieldDto>()
            .ForMember(d => d.LabelKey, o => o.MapFrom((s, _) => "BULK.FIELD." + s.Name))
            .ForMember(d => d.Type, o => o.MapFrom((s, _) => BulkValueNames.Of(s.Type)))
            .ForMember(d => d.AcceptedValues, o => o.MapFrom((s, _) => s.AcceptedValues.Count == 0 ? null : s.AcceptedValues));
        _ = CreateMap<BulkEntityDefinition, BulkEntityDto>()
            .ForMember(d => d.LabelKey, o => o.MapFrom((s, _) => "BULK.ENTITY." + s.Key))
            .ForMember(d => d.BulkUpdatable, o => o.MapFrom((s, _) => s.Importable && s.Fields.Any(f => f.BulkUpdatable)))
            .ForMember(d => d.DedupeKeys, o => o.MapFrom((s, _) => s.DedupeKeys.Select(k => new BulkDedupeKeyDto(k.Key, "BULK.DEDUPE." + k.Key, k.Value)).ToList()));
    }

    private static BulkOperationMetadata Metadata(BulkOperation operation) => BulkJson.Deserialize<BulkOperationMetadata>(operation.MetadataJson);

    private static int Progress(BulkOperation operation)
    {
        var done = string.Equals(operation.Status, BulkOperationStatuses.Completed, StringComparison.Ordinal)
            || string.Equals(operation.Status, BulkOperationStatuses.RolledBack, StringComparison.Ordinal);
        var share = operation.TotalRows <= 0 ? 0 : (int)Math.Min(100, operation.ProcessedRows * 100L / operation.TotalRows);
        return done ? 100 : share;
    }
}
