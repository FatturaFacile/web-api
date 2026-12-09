// <copyright file="SdiMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Sdi.Channels;
using FatturaFacile.Application.Sdi.Documents;
using FatturaFacile.Application.Sdi.Invoices;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper maps of the SDI module: the envelopes, their receipts and the inbound messages.
/// </summary>
public sealed class SdiMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SdiMappingProfile"/> class.
    /// </summary>
    public SdiMappingProfile()
    {
        _ = CreateMap<FpaDocument, FpaDocumentDto>()
            .ForCtorParam(nameof(FpaDocumentDto.ValidationErrors), options => options.MapFrom((source, _) => Json(source.ValidationErrors)))
            .ForMember(target => target.ValidationErrors, options => options.Ignore());
        _ = CreateMap<FpaDocument, FpaDocumentDetailDto>()
            .ForCtorParam(nameof(FpaDocumentDetailDto.ValidationErrors), options => options.MapFrom((source, _) => Json(source.ValidationErrors)))
            .ForCtorParam(nameof(FpaDocumentDetailDto.Notifications), options => options.MapFrom(_ => new List<FpaNotificationDto>()))
            .ForMember(target => target.ValidationErrors, options => options.Ignore())
            .ForMember(target => target.Notifications, options => options.Ignore());
        _ = CreateMap<SdiReceiptNotification, FpaNotificationDto>()
            .ForCtorParam(nameof(FpaNotificationDto.Type), options => options.MapFrom(source => source.NotificationType))
            .ForCtorParam(nameof(FpaNotificationDto.ErrorCodes), options => options.MapFrom((source, _) => Json(source.ErrorCodes)))
            .ForMember(target => target.Type, options => options.Ignore())
            .ForMember(target => target.ErrorCodes, options => options.Ignore());
        _ = CreateMap<SdiInboundLog, SdiInboundLogDto>();
        _ = CreateMap<SdiInvoiceMetadata, InvoiceSdiMetadataDto>();
        _ = CreateMap<SdiOutboundLog, SdiOutboundLogDto>()
            .ForCtorParam(nameof(SdiOutboundLogDto.Response), options => options.MapFrom((source, _) => Json(source.Response)))
            .ForMember(target => target.Response, options => options.Ignore());
    }

    private static JsonElement? Json(string? text) => text is null ? null : JsonElement.Parse(text);
}
