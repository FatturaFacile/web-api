// <copyright file="TransferPricingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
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
    }
}
