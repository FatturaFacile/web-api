// <copyright file="CollectionRemittancesMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CollectionRemittances.CreditLines;
using FatturaFacile.Application.CollectionRemittances.Mandates;
using FatturaFacile.Application.CollectionRemittances.Remittances;
using FatturaFacile.Application.CollectionRemittances.Unpaids;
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
        _ = CreateMap<CollectionRemittanceItem, RemittanceItemDto>()
            .ForMember(d => d.CustomerName, o => o.Ignore());
        _ = CreateMap<CollectionRemittanceBatch, RemittanceBatchDto>()
            .ForMember(d => d.BankName, o => o.Ignore())
            .ForMember(d => d.ItemsCount, o => o.Ignore())
            .ForMember(d => d.Items, o => o.Ignore())
            .ForMember(d => d.UnpaidReturns, o => o.Ignore())
            .ForMember(d => d.HasFile, o => o.MapFrom(s => s.GeneratedFilePath != null))
            .ForMember(d => d.FileName, o => o.MapFrom(s => s.GeneratedFileName))
            .ForMember(d => d.Files, o => o.MapFrom((s, _) => FileKinds(s)));
        _ = CreateMap<UnpaidReturn, UnpaidReturnDto>()
            .ForMember(d => d.BatchNumber, o => o.Ignore())
            .ForMember(d => d.CustomerName, o => o.Ignore())
            .ForMember(d => d.ReopenedDueDate, o => o.Ignore())
            .ForMember(d => d.ReopenedStatus, o => o.Ignore())
            .ForMember(d => d.PenaltyDebitNoteNumber, o => o.Ignore())
            .ForMember(d => d.PenaltyDebitNoteStatus, o => o.Ignore())
            .ForMember(d => d.Rating, o => o.Ignore());
        _ = CreateMap<PenaltyDebitNote, PenaltyNoteDto>();
        _ = CreateMap<DirectDebitMandate, MandateDto>()
            .ForMember(d => d.CustomerName, o => o.Ignore())
            .ForMember(d => d.HasSignedDocument, o => o.MapFrom(s => s.SignedMandateDocumentPath != null));
    }

    private static IReadOnlyList<string> FileKinds(CollectionRemittanceBatch batch)
    {
        (string Kind, string? Path)[] files =
        [
            ("main", batch.GeneratedFilePath),
            ("assifact", batch.AssifactXmlFilePath),
            ("fatturapa_cession", batch.FatturapaCessionXmlPath),
            ("cession_bordereau", batch.CessionBordereauPath),
        ];
        return [.. files.Where(f => f.Path is not null).Select(f => f.Kind)];
    }
}
