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
        _ = CreateMap<TaxRavvedimentoCalculation, TaxRavvedimentoCalculationDto>()
            .ForMember(d => d.F24Id, o => o.MapFrom(s => s.DelegationId))
            .ForMember(d => d.InterestBreakdownByYear, o => o.MapFrom((s, _) => ReadBreakdown(s.InterestBreakdown)));
        _ = CreateMap<TaxSwissSchedule, TaxSwissScheduleDto>()
            .ForMember(d => d.Pain001ExportId, o => o.MapFrom(s => s.LastPain001ExportId))
            .ForMember(d => d.Installments, o => o.Ignore());
        _ = CreateMap<TaxSwissInstallment, TaxSwissInstallmentDto>()
            .ForMember(d => d.HasQrBill, o => o.MapFrom(s => s.QrBillPayload != null))
            .ForMember(d => d.QrBillCreditor, o => o.MapFrom(s => s.QrBillCreditorName));
        _ = CreateMap<TaxVstDeclaration, TaxVstDeclarationDto>()
            .ForMember(d => d.FormData, o => o.MapFrom((s, _) => ReadJson(s.FormData)))
            .ForMember(d => d.DaysRemaining, o => o.Ignore())
            .ForMember(d => d.Overdue, o => o.Ignore())
            .ForMember(d => d.PaidLate, o => o.Ignore());
        _ = CreateMap<TaxVstRefundClaim, TaxVstRefundClaimDto>()
            .ForMember(d => d.FormData, o => o.MapFrom((s, _) => ReadJson(s.FormData)))
            .ForMember(d => d.DaysRemaining, o => o.Ignore())
            .ForMember(d => d.Expired, o => o.Ignore());
        _ = CreateMap<TaxPain001Export, TaxPain001ExportDto>()
            .ForMember(d => d.InstallmentIds, o => o.MapFrom((s, _) => JsonSerializer.Deserialize<List<Guid>>(s.InstallmentIds)));
    }

    private static IReadOnlyDictionary<string, TaxSectionSubtotal> ReadSubtotals(string? json)
    {
        var stored = json is null ? null : JsonSerializer.Deserialize<Dictionary<string, TaxSectionSubtotal>>(json);
        return stored ?? (IReadOnlyDictionary<string, TaxSectionSubtotal>)new Dictionary<string, TaxSectionSubtotal>(StringComparer.Ordinal);
    }

    private static JsonElement? ReadJson(string? json) => json is null ? null : JsonSerializer.Deserialize<JsonElement>(json);

    private static IReadOnlyList<TaxInterestYearDto> ReadBreakdown(string? json) =>
        json is null ? [] : JsonSerializer.Deserialize<List<TaxInterestYearDto>>(json) ?? [];

    private static IReadOnlyList<string>? ReadSources(string? json) => json is null ? null : JsonSerializer.Deserialize<List<string>>(json);
}
