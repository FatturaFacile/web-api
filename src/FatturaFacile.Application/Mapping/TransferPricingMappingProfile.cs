// <copyright file="TransferPricingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the transfer pricing entities to their DTOs.</summary>
public sealed class TransferPricingMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="TransferPricingMappingProfile"/> class.</summary>
    public TransferPricingMappingProfile()
    {
        _ = CreateMap<DriverCertification, DriverCertificationDto>();
        _ = CreateMap<BenefitCheck, BenefitCheckDto>();
        _ = CreateMap<CostClassificationRule, ClassificationRuleDto>();
        _ = CreateMap<TransferPricingAgreement, AgreementDto>()
            .ForMember(d => d.MarkupPercentage, o => o.MapFrom(s => s.MarkupPercentage.ToString("0.0000", CultureInfo.InvariantCulture)))
            .ForMember(d => d.VatRate, o => o.MapFrom(s => s.VatRate.ToString("0.00", CultureInfo.InvariantCulture)))
            .ForMember(d => d.SharedCostCenterIds, o => o.MapFrom(s => s.SharedCostCenterIds))
            .ForMember(d => d.ProviderName, o => o.Ignore())
            .ForMember(d => d.RecipientName, o => o.Ignore());
        _ = CreateMap<BenchmarkCorridor, BenchmarkDto>()
            .ForMember(d => d.IsGlobal, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<TransferPricingRun, RunDto>()
            .ForMember(d => d.TotalRawCosts, o => o.MapFrom(s => RunAmounts.Format(s.TotalRawCosts)))
            .ForMember(d => d.ExcludedShareholderCosts, o => o.MapFrom(s => RunAmounts.Format(s.ExcludedShareholderCosts)))
            .ForMember(d => d.PassthroughCosts, o => o.MapFrom(s => RunAmounts.Format(s.PassthroughCosts)))
            .ForMember(d => d.EligibleCostBase, o => o.MapFrom(s => RunAmounts.Format(s.EligibleCostBase)))
            .ForMember(d => d.AppliedMarkupAmount, o => o.MapFrom(s => RunAmounts.Format(s.AppliedMarkupAmount)))
            .ForMember(d => d.TotalRechargeAmount, o => o.MapFrom(s => RunAmounts.Format(s.TotalRechargeAmount)))
            .ForMember(d => d.ExchangeRate, o => o.MapFrom(s => s.ExchangeRate.ToString("0.000000", CultureInfo.InvariantCulture)));
        _ = CreateMap<TransferPricingRun, RunDetailDto>()
            .IncludeBase<TransferPricingRun, RunDto>()
            .ForMember(d => d.ByAgreement, o => o.Ignore())
            .ForMember(d => d.Waterfall, o => o.Ignore())
            .ForMember(d => d.CostSources, o => o.Ignore())
            .ForMember(d => d.Invoices, o => o.Ignore())
            .ForMember(d => d.Dossier, o => o.Ignore());
        _ = CreateMap<TransferPricingRunLine, RunLineDto>()
            .ForMember(d => d.RawAmount, o => o.MapFrom(s => RunAmounts.Format(s.RawAmount)))
            .ForMember(d => d.DriverSharePct, o => o.MapFrom(s => s.DriverSharePct.ToString("0.000000", CultureInfo.InvariantCulture)))
            .ForMember(d => d.AllocatedBaseAmount, o => o.MapFrom(s => RunAmounts.Format(s.AllocatedBaseAmount)))
            .ForMember(d => d.MarkupPct, o => o.MapFrom(s => s.MarkupPct.ToString("0.0000", CultureInfo.InvariantCulture)))
            .ForMember(d => d.MarkupAmount, o => o.MapFrom(s => RunAmounts.Format(s.MarkupAmount)))
            .ForMember(d => d.TotalLineAmount, o => o.MapFrom(s => RunAmounts.Format(s.TotalLineAmount)))
            .ForMember(d => d.BenefitTestEvidence, o => o.MapFrom((s, _) => Evidence(s.BenefitTestEvidenceJson)));
        _ = CreateMap<TransferPricingDossier, DossierDto>()
            .ForMember(d => d.RunCode, o => o.Ignore())
            .ForMember(d => d.ItCountryFile, o => o.MapFrom((s, _) => DossierJson.Read<DossierItalianFile>(s.ItCountryFileJson)))
            .ForMember(d => d.ChEstvDossier, o => o.MapFrom((s, _) => DossierJson.Read<DossierSwissFile>(s.ChEstvDossierJson)))
            .ForMember(d => d.CostBaseReconciliation, o => o.MapFrom((s, _) => DossierJson.Read<DossierItalianFile>(s.ItCountryFileJson).CostBaseReconciliation))
            .ForMember(d => d.BenefitTestEvidence, o => o.MapFrom((s, _) => DossierJson.Read<DossierEvidence>(s.BenefitTestEvidenceJson)));
        _ = CreateMap<TransferPricingRunInvoice, RunInvoiceDto>()
            .ForMember(d => d.NetAmount, o => o.MapFrom(s => RunAmounts.Format(s.NetAmount)))
            .ForMember(d => d.RecipientName, o => o.Ignore());
    }

    private static JsonElement? Evidence(string? json) => json is null ? null : JsonSerializer.Deserialize<JsonElement>(json);
}
