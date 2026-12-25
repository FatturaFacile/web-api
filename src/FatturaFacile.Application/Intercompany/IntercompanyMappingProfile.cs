// <copyright file="IntercompanyMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.Intercompany;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The mappings of the module.
/// </summary>
public sealed class IntercompanyMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IntercompanyMappingProfile"/> class.
    /// </summary>
    public IntercompanyMappingProfile()
    {
        _ = CreateMap<IntercompanyGroupSettings, IntercompanySettingsDto>()
            .ForMember(d => d.AmountTolerance, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.AmountTolerance)));
        _ = CreateMap<IntercompanyPartyLink, IntercompanyPartyLinkDto>()
            .ForMember(d => d.EntityName, o => o.Ignore())
            .ForMember(d => d.CounterpartyName, o => o.Ignore());
        _ = CreateMap<IntercompanyPeriodRate, IntercompanyPeriodRateDto>()
            .ForMember(d => d.Rate, o => o.MapFrom(s => IntercompanyNumbers.Rate(s.Rate)));
        _ = CreateMap<IntercompanySyncEvent, IntercompanySyncEventDto>()
            .ForMember(d => d.Context, o => o.MapFrom(s => Parse(s.Context)))
            .ForMember(d => d.Amount, o => o.MapFrom(s => s.Amount == null ? null : IntercompanyNumbers.Amount(s.Amount.Value)));
        _ = CreateMap<IntercompanyTransactionLink, IntercompanyTransactionDto>()
            .ForMember(d => d.SourceTenantName, o => o.Ignore())
            .ForMember(d => d.MirrorTenantName, o => o.Ignore())
            .ForMember(d => d.Events, o => o.Ignore())
            .ForMember(d => d.NetAmount, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.NetAmount)))
            .ForMember(d => d.TaxAmount, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.TaxAmount)))
            .ForMember(d => d.GrossAmount, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.GrossAmount)))
            .ForMember(d => d.SyncedPaidAmount, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.SyncedPaidAmount)))
            .ForMember(d => d.PaidVariance, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.PaidVariance)));
    }

    private static JsonElement Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
