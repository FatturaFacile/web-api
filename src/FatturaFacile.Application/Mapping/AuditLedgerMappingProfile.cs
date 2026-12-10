// <copyright file="AuditLedgerMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.AuditLedger.Exports;
using FatturaFacile.Application.AuditLedger.Integrity;
using FatturaFacile.Domain.AuditLedger;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// Maps the checkpoints, the verification runs and the exports of the audit ledger to their DTOs. Instants are presented as ISO 8601
/// UTC texts, as the Laravel API does.
/// </summary>
public sealed class AuditLedgerMappingProfile : Profile
{
    /// <summary>
    /// The path of the download of an export (the id is appended in the middle).
    /// </summary>
    public const string DownloadPathPrefix = "/api/v1/settings/audit-logs/exports/";

    /// <summary>
    /// Initializes a new instance of the <see cref="AuditLedgerMappingProfile"/> class.
    /// </summary>
    public AuditLedgerMappingProfile()
    {
        _ = CreateMap<AuditCheckpoint, AuditCheckpointDto>()
            .ForCtorParam(nameof(AuditCheckpointDto.CreatedAt), options => options.MapFrom(s => AuditCanonicalJson.Iso(s.CreatedAt)))
            .ForCtorParam(nameof(AuditCheckpointDto.AnchoredAt), options => options.MapFrom(s => AuditCanonicalJson.Iso(s.AnchoredAt)));
        _ = CreateMap<AuditCheckpoint, AuditLastCheckpointDto>()
            .ForCtorParam(nameof(AuditLastCheckpointDto.CreatedAt), options => options.MapFrom(s => AuditCanonicalJson.Iso(s.CreatedAt)))
            .ForCtorParam(nameof(AuditLastCheckpointDto.AnchoredAt), options => options.MapFrom(s => AuditCanonicalJson.Iso(s.AnchoredAt)));
        _ = CreateMap<AuditIntegrityRun, AuditIntegrityRunDto>()
            .ForCtorParam(nameof(AuditIntegrityRunDto.MissingRange), options => options.MapFrom(s => s.MissingFromSequence == null ? null : new AuditMissingRangeDto(s.MissingFromSequence.Value, s.MissingToSequence)))
            .ForCtorParam(nameof(AuditIntegrityRunDto.StartedAt), options => options.MapFrom(s => AuditCanonicalJson.Iso(s.StartedAt)))
            .ForCtorParam(nameof(AuditIntegrityRunDto.FinishedAt), options => options.MapFrom(s => AuditCanonicalJson.Iso(s.FinishedAt)));
        _ = CreateMap<AuditExport, AuditExportDto>()
            .ForCtorParam(nameof(AuditExportDto.From), options => options.MapFrom(s => AuditExportFinder.Day(s.FromDate)))
            .ForCtorParam(nameof(AuditExportDto.To), options => options.MapFrom(s => AuditExportFinder.Day(s.ToDate)))
            .ForCtorParam(nameof(AuditExportDto.Filters), options => options.MapFrom(s => ReadFilters(s.FiltersJson)))
            .ForCtorParam(nameof(AuditExportDto.Error), options => options.MapFrom(s => s.Status == AuditExport.StatusFailed ? "export_failed" : null))
            .ForCtorParam(nameof(AuditExportDto.CreatedAt), options => options.MapFrom(s => AuditCanonicalJson.Iso(s.CreatedAt)))
            .ForCtorParam(nameof(AuditExportDto.CompletedAt), options => options.MapFrom(s => AuditCanonicalJson.Iso(s.CompletedAt)))
            .ForCtorParam(nameof(AuditExportDto.DownloadUrl), options => options.MapFrom(s => s.Status == AuditExport.StatusCompleted ? DownloadPathPrefix + s.Id.ToString("D") + "/download" : null));
    }

    private static Dictionary<string, string> ReadFilters(string? json) =>
        (string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<Dictionary<string, string>>(json)) ?? [with(StringComparer.Ordinal)];
}
