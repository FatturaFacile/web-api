// <copyright file="QualityMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Quality.Analyses;
using FatturaFacile.Application.Quality.Audits;
using FatturaFacile.Application.Quality.Certificates;
using FatturaFacile.Application.Quality.Complaints;
using FatturaFacile.Application.Quality.ControlPlans;
using FatturaFacile.Application.Quality.Evidence;
using FatturaFacile.Application.Quality.Inspections;
using FatturaFacile.Application.Quality.Instruments;
using FatturaFacile.Application.Quality.Ncrs;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.Quality.Procedures;
using FatturaFacile.Application.Quality.Spc;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the quality module.</summary>
public sealed class QualityMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="QualityMappingProfile"/> class.</summary>
    public QualityMappingProfile()
    {
        _ = CreateMap<QualityControlPlan, ControlPlanDto>()
            .ForMember(d => d.Parameters, o => o.Ignore());
        _ = CreateMap<QualityCheckParameter, ControlPlanParameterDto>();
        _ = CreateMap<QualityControlPlan, InspectionPlanDto>();
        _ = CreateMap<QualityInspection, InspectionDto>()
            .ForMember(d => d.NcrId, o => o.MapFrom(s => s.NonconformityId))
            .ForMember(d => d.Plan, o => o.Ignore())
            .ForMember(d => d.Parameters, o => o.Ignore())
            .ForMember(d => d.Measurements, o => o.Ignore());
        _ = CreateMap<QualityInspectionMeasurement, InspectionMeasurementDto>()
            .ForMember(d => d.HasAttachment, o => o.MapFrom(s => s.AttachmentPath != null));
        _ = CreateMap<QualityCertificate, CertificateDto>();
        _ = CreateMap<QualityNonconformity, NcrDto>()
            .ForMember(d => d.EightD, o => o.Ignore())
            .ForMember(d => d.SourceType, o => o.MapFrom(s => NcrVocabulary.SourceTypeOf(s.Source)))
            .ForMember(d => d.Status, o => o.MapFrom(s => NcrVocabulary.StatusOf(s.Status, s.Disposition)))
            .ForMember(d => d.LotId, o => o.MapFrom(s => s.StockLotId))
            .ForMember(d => d.LotCode, o => o.MapFrom(s => s.LotNumber))
            .ForMember(d => d.SupplierId, o => o.MapFrom(s => s.SupplierId ?? (s.Source == NcrVocabulary.SupplierSource ? s.ContactId : null)))
            .ForMember(d => d.Quantity, o => o.MapFrom(s => s.AffectedQuantity ?? 0m))
            .ForMember(d => d.Currency, o => o.MapFrom(s => s.CostCurrency))
            .ForMember(d => d.Copq, o => o.MapFrom(s => new NcrCopqDto(s.ScrapCost, s.ReworkLaborCost, s.ReworkMaterialCost, s.AdminCost, s.ReturnCost, s.NonQualityCost ?? 0m)))
            .ForMember(d => d.Documents, o => o.MapFrom(s => new NcrDocumentsDto(s.ReworkOrderId, s.ScrapWriteoffId, s.SupplierReturnId)))
            .ForMember(d => d.OpenedAt, o => o.MapFrom(s => s.DetectedAt));
        _ = CreateMap<QualityNonconformity, NonconformityDto>()
            .ForMember(d => d.IsOverdue, o => o.Ignore())
            .ForMember(d => d.CapaActions, o => o.Ignore())
            .ForMember(d => d.Events, o => o.Ignore())
            .ForMember(d => d.RcaAnalyses, o => o.Ignore())
            .ForMember(d => d.Evidence, o => o.Ignore());
        _ = CreateMap<QualityEvidence, EvidenceDto>()
            .ForMember(d => d.IsImage, o => o.MapFrom(s => s.Kind == QualityVocabulary.Photo))
            .ForMember(d => d.FileUrl, o => o.MapFrom(s => "/api/v1/quality/evidence/" + s.Id + "/file"));
        _ = CreateMap<QualityAudit, AuditDto>()
            .ForMember(d => d.Checklist, o => o.Ignore())
            .ForMember(d => d.Findings, o => o.Ignore());
        _ = CreateMap<QualityAuditChecklistItem, AuditChecklistItemDto>();
        _ = CreateMap<QualityAuditFinding, AuditFindingDto>();
        _ = CreateMap<QualityComplaint, ComplaintDto>();
        _ = CreateMap<QualityInstrument, InstrumentDto>()
            .ForMember(d => d.CalibrationStatus, o => o.Ignore());
        _ = CreateMap<QualityCalibration, CalibrationDto>();
        _ = CreateMap<QualitySpcCharacteristic, SpcCharacteristicDto>();
        _ = CreateMap<QualitySpcSample, SpcSampleDto>()
            .ForMember(d => d.Measurements, o => o.Ignore())
            .ForMember(d => d.Violations, o => o.Ignore());
        _ = CreateMap<QualityProcedure, ProcedureDto>();
        _ = CreateMap<QualityRootCauseAnalysis, RcaAnalysisDto>()
            .ForMember(d => d.Content, o => o.Ignore());
        _ = CreateMap<QualityCapaAction, CapaActionDto>()
            .ForMember(d => d.IsOverdue, o => o.Ignore())
            .ForMember(d => d.IsVerificationOverdue, o => o.Ignore());
        _ = CreateMap<QualityNonconformityEvent, NonconformityEventDto>()
            .ForMember(d => d.Payload, o => o.Ignore());
    }
}
