// <copyright file="CustomsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Customs;
using FatturaFacile.Application.Customs.Assessments;
using FatturaFacile.Application.Customs.Consolidations;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Customs.ImportBills;
using FatturaFacile.Application.Customs.OriginCertificates;
using FatturaFacile.Application.Customs.Portal;
using FatturaFacile.Application.Customs.Quotes;
using FatturaFacile.Application.Customs.Tariffs;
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
        _ = CreateMap<CustomsDossier, CustomsDossierDto>()
            .ForMember(d => d.Charges, o => o.Ignore())
            .ForMember(d => d.Documents, o => o.Ignore())
            .ForMember(d => d.Deliveries, o => o.Ignore())
            .ForMember(d => d.Declarations, o => o.Ignore())
            .ForMember(d => d.Quotes, o => o.Ignore());
        _ = CreateMap<CustomsQuote, CustomsQuoteDto>()
            .ForMember(d => d.Lines, o => o.Ignore());
        _ = CreateMap<CustomsQuoteLine, CustomsQuoteLineDto>();
        _ = CreateMap<CustomsConsolidation, CustomsConsolidationDto>()
            .ForMember(d => d.Dossiers, o => o.Ignore());
        _ = CreateMap<CustomsOriginCertificate, CustomsCertificateDto>()
            .ForMember(d => d.IsExpired, o => o.Ignore())
            .ForMember(d => d.Evaluation, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore())
            .ForMember(d => d.LinesCount, o => o.Ignore());
        _ = CreateMap<CustomsOriginCertificateLine, CustomsCertificateLineDto>();
        _ = CreateMap<CustomsDossierCharge, CustomsDossierChargeDto>();
        _ = CreateMap<CustomsDossierDocument, CustomsDossierDocumentDto>();
        _ = CreateMap<CustomsDossierDelivery, CustomsDossierDeliveryDto>();
        _ = CreateMap<CustomsShipmentRequest, CustomsShipmentRequestDto>();
        _ = CreateMap<CustomsAssessmentDecision, CustomsAssessmentDecisionDto>()
            .ForMember(d => d.LedgerPosting, o => o.Ignore());
        _ = CreateMap<CustomsLedgerPosting, CustomsLedgerPostingDto>();
        _ = CreateMap<CustomsRetrievalRun, CustomsRetrievalRunDto>()
            .ForMember(d => d.Errors, o => o.Ignore());
        _ = CreateMap<CustomsDossier, CustomsPortalDossierDto>();
        _ = CreateMap<CustomsTariffGrid, CustomsTariffGridDto>()
            .ForMember(d => d.Rates, o => o.Ignore());
        _ = CreateMap<CustomsTariffGridRate, CustomsTariffRateDto>();
        _ = CreateMap<CustomsServiceDiscount, CustomsServiceDiscountDto>();
        _ = CreateMap<CustomsImportBill, CustomsImportBillDto>();
        _ = CreateMap<CustomsTariffGroup, CustomsTariffHistoryDto>()
            .ForMember(d => d.LastItemId, o => o.Ignore());
    }
}
