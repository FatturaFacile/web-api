// <copyright file="DigitalPreservationMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DigitalPreservation;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the digital preservation batches.</summary>
public sealed class DigitalPreservationMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="DigitalPreservationMappingProfile"/> class.</summary>
    public DigitalPreservationMappingProfile()
    {
        _ = CreateMap<PreservationBatch, PreservationBatchDto>()
            .ForMember(d => d.HasRdv, o => o.MapFrom(s => s.RdvReceipt != null))
            .ForMember(d => d.ItemCount, o => o.Ignore())
            .ForMember(d => d.TotalSizeBytes, o => o.Ignore())
            .ForMember(d => d.Rfc3161GenTime, o => o.Ignore())
            .ForMember(d => d.RetentionUntil, o => o.Ignore())
            .ForMember(d => d.HasTimestamp, o => o.Ignore())
            .ForMember(d => d.Items, o => o.Ignore());
        _ = CreateMap<PreservationProcedureDossier, ProcedureDossierDto>();
        _ = CreateMap<PreservationItem, PreservationBatchItemDto>()
            .ForMember(d => d.Size, o => o.MapFrom(s => s.SizeBytes))
            .ForMember(d => d.BatchId, o => o.Ignore())
            .ForMember(d => d.BatchNumber, o => o.Ignore())
            .ForMember(d => d.BatchStatus, o => o.Ignore());
        _ = CreateMap<PreservationPeriodicCheck, PreservationPeriodicCheckDto>()
            .ForMember(d => d.Details, o => o.MapFrom(s => PreservationJson.ReadObject(s.DetailsJson)));
    }
}
