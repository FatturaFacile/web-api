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
