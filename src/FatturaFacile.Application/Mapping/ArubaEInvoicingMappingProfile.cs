// <copyright file="ArubaEInvoicingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the Aruba e-invoicing entities.</summary>
public sealed class ArubaEInvoicingMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ArubaEInvoicingMappingProfile"/> class.</summary>
    public ArubaEInvoicingMappingProfile()
    {
        _ = CreateMap<ArubaDownload, ArubaDownloadDto>()
            .ForMember(d => d.Ready, o => o.MapFrom(s => s.Status == ArubaDownloadStatuses.Ready));
        _ = CreateMap<ArubaMulticedente, ArubaMulticedenteDto>();
        _ = CreateMap<ArubaEsitoCommittente, ArubaEsitoDto>()
            .ForMember(d => d.TransmissionId, o => o.MapFrom(s => s.ArubaTransmissionId));
        _ = CreateMap<ArubaFinancialCommunication, ArubaFinancialCommunicationDto>()
            .ForMember(d => d.HasPdd, o => o.MapFrom(s => s.PddPath != null));
        _ = CreateMap<ArubaNotification, ArubaNotificationDto>()
            .ForMember(d => d.TransmissionId, o => o.MapFrom(s => s.ArubaTransmissionId))
            .ForMember(d => d.XmlContent, o => o.Ignore());
        _ = CreateMap<ArubaTransmission, ArubaTransmissionDto>()
            .ForMember(d => d.IsFinal, o => o.MapFrom(s => ArubaInvoiceStatuses.IsFinal(s.Status)))
            .ForMember(d => d.Sender, o => o.MapFrom(s => new ArubaPartyDto(s.SenderDescription, s.SenderVatCode, s.SenderFiscalCode)))
            .ForMember(d => d.Receiver, o => o.MapFrom(s => new ArubaPartyDto(s.ReceiverDescription, s.ReceiverVatCode, s.ReceiverFiscalCode)))
            .ForMember(d => d.HasXml, o => o.MapFrom(s => s.XmlPath != null))
            .ForMember(d => d.HasZip, o => o.MapFrom(s => s.ZipPath != null))
            .ForMember(d => d.HasPdd, o => o.MapFrom(s => s.PddPath != null))
            .ForMember(d => d.Notifications, o => o.Ignore())
            .ForMember(d => d.Esiti, o => o.Ignore());
    }
}
