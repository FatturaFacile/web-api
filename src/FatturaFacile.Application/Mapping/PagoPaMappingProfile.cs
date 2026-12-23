// <copyright file="PagoPaMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Domain.PagoPaEbillHub;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the entities of PagoPA.</summary>
public sealed class PagoPaMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="PagoPaMappingProfile"/> class.</summary>
    public PagoPaMappingProfile()
    {
        _ = CreateMap<PagoPaIntermediaryConfig, PagoPaConfigDto>()
            .ForMember(d => d.HasCredentials, o => o.MapFrom(s => !string.IsNullOrEmpty(s.ApiKey)))
            .ForMember(d => d.HasAppIoKey, o => o.MapFrom(s => !string.IsNullOrEmpty(s.AppIoApiKey)))
            .ForMember(d => d.SplitRules, o => o.MapFrom(s => PagoPaSplitJson.Rules(s.SplitRules)))
            .ForMember(d => d.WebhookPath, o => o.MapFrom(s => PagoPaWebhooks.PathOf(s.WebhookSlug)));
        _ = CreateMap<PagoPaDebtPosition, PagoPaDebtPositionDto>()
            .ForMember(d => d.InvoiceNumber, o => o.Ignore())
            .ForMember(d => d.QrPayload, o => o.Ignore())
            .ForMember(d => d.Installments, o => o.Ignore())
            .ForMember(d => d.HasNoticePdf, o => o.MapFrom(s => s.NoticePdfPath != null))
            .ForMember(d => d.MultiBeneficiarySplits, o => o.MapFrom(s => PagoPaSplitJson.Rules(s.MultiBeneficiarySplits)));
        _ = CreateMap<PagoPaInstallment, PagoPaInstallmentDto>()
            .ForMember(d => d.TransferBreakdown, o => o.MapFrom(s => PagoPaSplitJson.Transfers(s.TransferBreakdown)));
        _ = CreateMap<PagoPaFdrFlow, PagoPaFdrFlowDto>()
            .ForMember(d => d.DiscrepancyNotes, o => o.MapFrom(s => PagoPaFlowNotes.Read(s.DiscrepancyNotes)))
            .ForMember(d => d.Items, o => o.Ignore());
        _ = CreateMap<PagoPaFdrFlowItem, PagoPaFdrItemDto>();
        _ = CreateMap<PagoPaRtReceipt, PagoPaRtReceiptDto>();
    }
}
