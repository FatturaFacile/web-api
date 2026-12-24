// <copyright file="TaxPaymentMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the tax payment compliance entities to their DTOs.</summary>
public sealed class TaxPaymentMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="TaxPaymentMappingProfile"/> class.</summary>
    public TaxPaymentMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<TaxCredit, TaxCreditDto>()
            .ForMember(d => d.ResidualAmount, o => o.MapFrom(s => s.OriginalAmount - s.UsedAmount));
        _ = CreateMap<TaxPaymentCode, TaxPaymentCodeDto>();
        _ = CreateMap<TaxLegalInterestRate, LegalInterestRateDto>();
        _ = CreateMap<TaxpayerProfile, TaxpayerProfileDto>();
        _ = CreateMap<TaxF24Line, TaxF24LineDto>();
        _ = CreateMap<TaxF24Delegation, TaxF24Dto>()
            .ForMember(d => d.Sections, o => o.MapFrom((s, _) => ReadSubtotals(s.SectionSubtotals).Keys.ToList()))
            .ForMember(d => d.SectionSubtotals, o => o.MapFrom((s, _) => ReadSubtotals(s.SectionSubtotals)))
            .ForMember(d => d.CompileSources, o => o.MapFrom((s, _) => ReadSources(s.CompileSources)))
            .ForMember(d => d.HasPdf, o => o.MapFrom(s => s.PdfPath != null))
            .ForMember(d => d.HasQuietanza, o => o.MapFrom(s => s.QuietanzaPdfPath != null))
            .ForMember(d => d.Lines, o => o.Ignore());
    }

    private static IReadOnlyDictionary<string, TaxSectionSubtotal> ReadSubtotals(string? json)
    {
        var stored = json is null ? null : JsonSerializer.Deserialize<Dictionary<string, TaxSectionSubtotal>>(json);
        return stored ?? (IReadOnlyDictionary<string, TaxSectionSubtotal>)new Dictionary<string, TaxSectionSubtotal>(StringComparer.Ordinal);
    }

    private static IReadOnlyList<string>? ReadSources(string? json) => json is null ? null : JsonSerializer.Deserialize<List<string>>(json);
}
