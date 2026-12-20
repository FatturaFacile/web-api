// <copyright file="PagoPaEbillHubMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.PagoPaEbillHub;
using FatturaFacile.Domain.PagoPaEbillHub;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the entities of the PagoPA and eBill hub.</summary>
public sealed class PagoPaEbillHubMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="PagoPaEbillHubMappingProfile"/> class.</summary>
    public PagoPaEbillHubMappingProfile()
    {
        _ = CreateMap<EbillBillerProfile, EbillBillerDto>()
            .ForMember(d => d.CompanyName, o => o.Ignore())
            .ForMember(d => d.HasCertificate, o => o.MapFrom(s => !string.IsNullOrEmpty(s.SigningCertificatePem)))
            .ForMember(d => d.HasPrivateKey, o => o.MapFrom(s => !string.IsNullOrEmpty(s.PrivateKeyPem)))
            .ForMember(d => d.WebhookPath, o => o.MapFrom(s => EbillHubWebhooks.PathOf(s.WebhookSlug)));
        _ = CreateMap<EbillRecipientSubscription, EbillSubscriptionDto>();
    }
}
