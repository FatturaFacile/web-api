// <copyright file="SddCollectionMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Treasury.SddCollections;
using FatturaFacile.Application.Treasury.Seda;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the SEPA collections and the SEDA messages.</summary>
public sealed class SddCollectionMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="SddCollectionMappingProfile"/> class.</summary>
    public SddCollectionMappingProfile()
    {
        _ = CreateMap<SddPreNotification, SddPreNotificationDto>();
        _ = CreateMap<SddCollectionItem, SddCollectionItemDto>();
        _ = CreateMap<SddCollectionBatch, SddCollectionBatchDto>()
            .ForCtorParam(nameof(SddCollectionBatchDto.Items), options => options.MapFrom(_ => (IReadOnlyList<SddCollectionItemDto>?)null));
        _ = CreateMap<SedaMessage, SedaMessageDto>();
    }
}
