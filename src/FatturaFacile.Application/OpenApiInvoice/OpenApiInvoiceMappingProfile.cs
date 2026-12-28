// <copyright file="OpenApiInvoiceMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.OpenApiInvoice;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The maps of the OpenAPI.com Invoice rows.</summary>
public sealed class OpenApiInvoiceMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="OpenApiInvoiceMappingProfile"/> class.</summary>
    public OpenApiInvoiceMappingProfile()
    {
        _ = CreateMap<OaiCompanyConfiguration, OaiConfigurationDto>()
            .ForMember(d => d.Flags, o => o.MapFrom((s, _) => Element(s.FlagsJson, "{}")))
            .ForMember(d => d.Address, o => o.MapFrom((s, _) => Element(s.AddressJson, fallback: null)))
            .ForMember(d => d.Stores, o => o.MapFrom((s, _) => Element(s.StoresJson, "[]")))
            .ForMember(d => d.ApiConfigurations, o => o.MapFrom((s, _) => Element(s.ApiConfigurationsJson, "[]")))
            .ForMember(d => d.Annuaire, o => o.MapFrom((s, _) => Element(s.AnnuaireJson, fallback: null)));
        _ = CreateMap<OaiCashier, OaiCashierDto>();
        _ = CreateMap<OaiStoreEvent, OaiStoreEventDto>()
            .ForMember(d => d.RequestData, o => o.MapFrom((s, _) => Element(s.RequestDataJson, fallback: null)))
            .ForMember(d => d.Response, o => o.MapFrom((s, _) => Element(s.ResponseJson, fallback: null)));
        _ = CreateMap<OaiReceipt, OaiReceiptDto>()
            .ForMember(d => d.Kind, o => o.MapFrom((s, _) => OaiReceiptKinds.Segment(s.Kind)))
            .ForMember(d => d.Items, o => o.MapFrom((s, _) => Element(s.ItemsJson, "[]")));
        _ = CreateMap<OaiInvoice, OaiInvoiceDto>()
            .ForMember(d => d.Sender, o => o.MapFrom((s, _) => Element(s.SenderJson, fallback: null)))
            .ForMember(d => d.Recipient, o => o.MapFrom((s, _) => Element(s.RecipientJson, fallback: null)))
            .ForMember(d => d.Details, o => o.MapFrom((s, _) => Element(s.DetailsJson, fallback: null)))
            .ForMember(d => d.Attachments, o => o.MapFrom((s, _) => (JsonElement?)OaiInvoiceAttachments.Present(s.AttachmentsJson)))
            .ForMember(d => d.HasXml, o => o.MapFrom((s, _) => string.Equals(s.Country, OaiCountries.Italy, StringComparison.Ordinal) && (s.XmlPayload is not null || s.RemoteId is not null)))
            .ForMember(d => d.HasPdf, o => o.MapFrom((s, _) => string.Equals(s.Country, OaiCountries.Italy, StringComparison.Ordinal) && s.RemoteId is not null))
            .ForMember(d => d.Events, o => o.Ignore());
        _ = CreateMap<OaiInvoiceEvent, OaiInvoiceEventDto>()
            .ForMember(d => d.Payload, o => o.MapFrom((s, _) => Element(s.PayloadJson, fallback: null)));
        _ = CreateMap<OaiEreport, OaiEreportDto>()
            .ForMember(d => d.Payload, o => o.MapFrom((s, _) => Element(s.PayloadJson, fallback: null)));
        _ = CreateMap<OaiWebhookEvent, OaiWebhookEventDto>()
            .ForMember(d => d.Payload, o => o.MapFrom((s, _) => Element(s.PayloadJson, fallback: null)));
        _ = CreateMap<OaiApiLog, OaiApiLogDto>()
            .ForMember(d => d.RequestSummary, o => o.MapFrom((s, _) => Element(s.RequestSummaryJson, fallback: null)))
            .ForMember(d => d.ResponseSummary, o => o.MapFrom((s, _) => Element(s.ResponseSummaryJson, fallback: null)));
    }

    /// <summary>Reads stored JSON as an element: the OpenAPI document generator overflows on the recursive node types.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <param name="fallback">The JSON used when nothing is stored.</param>
    /// <returns>The element, or nothing.</returns>
    private static JsonElement? Element(string? json, string? fallback)
    {
        var text = string.IsNullOrWhiteSpace(json) ? fallback : json;
        if (text is null)
        {
            return null;
        }

        using var document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }
}
