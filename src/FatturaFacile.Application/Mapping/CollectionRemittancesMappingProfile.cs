// <copyright file="CollectionRemittancesMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CollectionRemittances.CreditLines;
using FatturaFacile.Application.CollectionRemittances.Mandates;
using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the collection remittances.</summary>
public sealed class CollectionRemittancesMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="CollectionRemittancesMappingProfile"/> class.</summary>
    public CollectionRemittancesMappingProfile()
    {
        _ = CreateMap<BankCreditLine, CreditLineDto>()
            .ForMember(d => d.TrafficLight, o => o.MapFrom(s => TrafficLights.ForPercentage(s.UtilizationPercentage)));
        _ = CreateMap<CollectionRemittanceBatch, ActiveBatchDto>();
        _ = CreateMap<DirectDebitMandate, MandateDto>()
            .ForMember(d => d.CustomerName, o => o.Ignore())
            .ForMember(d => d.HasSignedDocument, o => o.MapFrom(s => s.SignedMandateDocumentPath != null));
    }
}
