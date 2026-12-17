// <copyright file="PlmMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Plm.CadImports;
using FatturaFacile.Application.Plm.ChangeOrders;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Application.Plm.Documents;
using FatturaFacile.Application.Plm.Revisions;
using FatturaFacile.Domain.Plm;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps product lifecycle management.</summary>
public sealed class PlmMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="PlmMappingProfile"/> class.</summary>
    public PlmMappingProfile()
    {
        _ = CreateMap<ItemRevision, RevisionDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId))
            .ForMember(d => d.Item, o => o.Ignore())
            .ForMember(d => d.EbomStructureJson, o => o.MapFrom((s, _) => PlmJson.Read(s.EbomStructureJson)))
            .ForMember(d => d.CadDrawingPdfAndStepFileIds, o => o.MapFrom((s, _) => PlmJson.ReadList(s.CadDrawingPdfAndStepFileIds)))
            .ForMember(d => d.RegulatoryMetadataJson, o => o.MapFrom((s, _) => PlmJson.Read(s.RegulatoryMetadataJson)))
            .ForMember(d => d.MesDrawingObsoleteWatermark, o => o.MapFrom(s => s.IsObsoleteForMes));

        _ = CreateMap<ChangeOrder, ChangeOrderDto>()
            .ForMember(d => d.ApprovalsMatrixJson, o => o.Ignore())
            .ForMember(d => d.Approvals, o => o.Ignore())
            .ForMember(d => d.AffectedItems, o => o.Ignore())
            .ForMember(d => d.AffectedBoms, o => o.Ignore())
            .ForMember(d => d.CutoverSummaryJson, o => o.MapFrom((s, _) => PlmJson.Read(s.CutoverSummaryJson)));
        _ = CreateMap<ChangeApproval, ChangeApprovalDto>()
            .ForMember(d => d.ApproverName, o => o.Ignore());
        _ = CreateMap<AffectedItem, AffectedItemDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId))
            .ForMember(d => d.ItemCode, o => o.Ignore())
            .ForMember(d => d.ItemName, o => o.Ignore());
        _ = CreateMap<AffectedBom, AffectedBomDto>()
            .ForMember(d => d.BomNumber, o => o.Ignore())
            .ForMember(d => d.BomName, o => o.Ignore())
            .ForMember(d => d.BomRevision, o => o.Ignore())
            .ForMember(d => d.BomStatus, o => o.Ignore());

        _ = CreateMap<TechnicalDocumentVersion, DocumentVersionDto>()
            .ForMember(d => d.UploadedBy, o => o.MapFrom(s => s.CreatedBy))
            .ForMember(d => d.Previewable, o => o.MapFrom((s, _) => PlmVocabulary.PreviewableExtensions.Contains(s.Extension, StringComparer.Ordinal)));
        _ = CreateMap<TechnicalDocument, DocumentDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId))
            .ForMember(d => d.Item, o => o.Ignore())
            .ForMember(d => d.Revision, o => o.Ignore())
            .ForMember(d => d.Versions, o => o.Ignore())
            .ForMember(d => d.AuditTrail, o => o.MapFrom((s, _) => PlmJson.ReadList(s.AuditTrailJson)));
        _ = CreateMap<CadImportSession, CadImportDto>()
            .ForMember(d => d.Product, o => o.Ignore())
            .ForMember(d => d.SourceFileMetadata, o => o.MapFrom((s, _) => PlmJson.Read(s.SourceFileMetadataJson)))
            .ForMember(d => d.ParsedPartListJson, o => o.MapFrom((s, _) => PlmJson.ReadList(s.ParsedPartListJson)))
            .ForMember(d => d.CreatedPartsJson, o => o.MapFrom((s, _) => PlmJson.ReadList(s.CreatedPartsJson)))
            .ForMember(d => d.ChangedQuantitiesDiffList, o => o.MapFrom((s, _) => PlmJson.ReadList(s.ChangedQuantitiesJson)))
            .ForMember(d => d.RemovedPartsList, o => o.MapFrom((s, _) => PlmJson.ReadList(s.RemovedPartsJson)))
            .ForMember(d => d.SideBySideDiffJson, o => o.MapFrom((s, _) => PlmJson.Read(s.SideBySideDiffJson)))
            .ForMember(d => d.CostRollupComparisonJson, o => o.MapFrom((s, _) => PlmJson.Read(s.CostRollupJson)))
            .ForMember(d => d.ValidationWarningsJson, o => o.MapFrom((s, _) => PlmJson.ReadList(s.ValidationWarningsJson)));
    }
}
