// <copyright file="WithholdingRecipientMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.WithholdingRecipients;
using FatturaFacile.Application.WithholdingRecipients.Calculation;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the withholding recipients entities and calculations to their DTOs.</summary>
public sealed class WithholdingRecipientMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="WithholdingRecipientMappingProfile"/> class.</summary>
    public WithholdingRecipientMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<RecipientProfile, RecipientDto>()
            .ForMember(d => d.Currency, o => o.MapFrom(s => RecipientRegimes.Currency(s.Regime)))
            .ForMember(d => d.CuCausal, o => o.MapFrom(s => s.CuCausal ?? RecipientRegimes.DefaultCuCausal(s.Regime, s.EnasarcoMandate)))
            .ForMember(d => d.Certificates, o => o.Ignore())
            .ForMember(d => d.InlNotifications, o => o.Ignore());
        _ = CreateMap<AgentReducedWithholdingCertificate, RecipientCertificateDto>()
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.ReceivedInTime, o => o.MapFrom(s => s.ReceivedOn <= s.ValidFrom));
        _ = CreateMap<OccasionalInlNotification, RecipientInlNotificationDto>()
            .ForMember(d => d.SentBeforeStart, o => o.MapFrom((s, _) => s.SentAt is { } at && DateOnly.FromDateTime(at) <= s.WorkStartDate))
            .ForMember(d => d.Payload, o => o.MapFrom((s, _) => ReadPayload(s.Payload)));
        _ = CreateMap<CuAutonomousRecord, CuRecordDto>()
            .ForMember(d => d.RecipientName, o => o.Ignore())
            .ForMember(d => d.TaxCode, o => o.Ignore())
            .ForMember(d => d.Payload, o => o.MapFrom((s, _) => ReadPayload(s.Payload)));
        _ = CreateMap<RecipientSettlement, RecipientSettlementDto>()
            .ForMember(d => d.RecipientName, o => o.Ignore())
            .ForMember(d => d.F24Lines, o => o.MapFrom((s, _) => ReadList<RecipientF24LineDto>(s.F24Lines)))
            .ForMember(d => d.Warnings, o => o.MapFrom((s, _) => ReadList<string>(s.Warnings)))
            .ForMember(d => d.Breakdown, o => o.MapFrom((s, _) => ReadBreakdown(s.Breakdown)));
        _ = CreateMap<CompensationResult, CompensationSimulationDto>()
            .ForMember(d => d.GrossAmount, o => o.MapFrom(s => s.Gross))
            .ForMember(d => d.IrpefWithholding, o => o.MapFrom(s => s.Withholding))
            .ForMember(d => d.NonTaxableAmount, o => o.MapFrom(s => s.NonTaxable))
            .ForMember(d => d.EffectiveWithholdingRate, o => o.MapFrom(s => s.EffectiveRate));
    }

    private static List<T> ReadList<T>(string? json) => json is null ? [] : JsonSerializer.Deserialize<List<T>>(json) ?? [];

    private static RecipientSettlementBreakdownDto? ReadBreakdown(string? json) =>
        json is null ? null : JsonSerializer.Deserialize<RecipientSettlementBreakdownDto>(json);

    private static JsonElement? ReadPayload(string? json) => json is null ? null : JsonSerializer.Deserialize<JsonElement>(json);
}
