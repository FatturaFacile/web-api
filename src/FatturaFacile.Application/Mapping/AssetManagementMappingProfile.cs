// <copyright file="AssetManagementMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Assets;
using FatturaFacile.Application.AssetManagement.Categories;
using FatturaFacile.Application.AssetManagement.Classes;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.AssetManagement.FiscalRates;
using FatturaFacile.Application.AssetManagement.Locations;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the asset management module.</summary>
public sealed class AssetManagementMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="AssetManagementMappingProfile"/> class.</summary>
    public AssetManagementMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<AssetCategory, AssetCategoryDto>()
            .ForMember(d => d.StatutoryRatePercent, o => o.MapFrom(s => AssetFormat.Rate(s.StatutoryRatePercent, 2)))
            .ForMember(d => d.SalvageValuePercent, o => o.MapFrom(s => AssetFormat.Rate(s.SalvageValuePercent, 2)))
            .ForMember(d => d.DecliningBalanceFactor, o => o.MapFrom(s => AssetFormat.OptionalRate(s.DecliningBalanceFactor, 4)))
            .ForMember(d => d.FiscalRatePercent, o => o.MapFrom(s => AssetFormat.OptionalRate(s.FiscalRatePercent, 4)))
            .ForMember(d => d.Translations, o => o.MapFrom(s => AssetFormat.Json(s.TranslationsJson)));
        _ = CreateMap<AssetClass, AssetClassDto>();
        _ = CreateMap<AssetLocation, AssetLocationDto>();
        _ = CreateMap<FiscalDepreciationRate, FiscalRateDto>()
            .ForMember(d => d.LocalizedCategoryName, o => o.Ignore())
            .ForMember(d => d.DecliningRatePercent, o => o.MapFrom(s => AssetFormat.OptionalRate(s.DecliningRatePercent, 4)))
            .ForMember(d => d.LinearRatePercent, o => o.MapFrom(s => AssetFormat.OptionalRate(s.LinearRatePercent, 4)))
            .ForMember(d => d.ImmediateExpensingThreshold, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.ImmediateExpensingThreshold)))
            .ForMember(d => d.Translations, o => o.MapFrom(s => AssetFormat.Json(s.TranslationsJson)));
        _ = CreateMap<ManagedAsset, ManagedAssetDto>()
            .ForMember(d => d.AcquisitionCost, o => o.MapFrom(s => AssetFormat.Money(s.AcquisitionCost)))
            .ForMember(d => d.CapitalizedCost, o => o.MapFrom(s => AssetFormat.Money(s.CapitalizedCost)))
            .ForMember(d => d.SalvageValue, o => o.MapFrom(s => AssetFormat.Money(s.SalvageValue)))
            .ForMember(d => d.DepreciableBase, o => o.MapFrom(s => AssetFormat.Money(s.DepreciableBase)))
            .ForMember(d => d.AccumulatedDepreciation, o => o.MapFrom(s => AssetFormat.Money(s.AccumulatedDepreciation)))
            .ForMember(d => d.ImpairmentLossTotal, o => o.MapFrom(s => AssetFormat.Money(s.ImpairmentLossTotal)))
            .ForMember(d => d.RevaluationSurplusTotal, o => o.MapFrom(s => AssetFormat.Money(s.RevaluationSurplusTotal)))
            .ForMember(d => d.CarryingAmount, o => o.MapFrom(s => AssetFormat.Money(s.CarryingAmount)))
            .ForMember(d => d.ReplacementCost, o => o.MapFrom(s => AssetFormat.Money(s.ReplacementCost)))
            .ForMember(d => d.DepreciationRatePercent, o => o.MapFrom(s => AssetFormat.Rate(s.DepreciationRatePercent, 2)))
            .ForMember(d => d.DecliningBalanceFactor, o => o.MapFrom(s => AssetFormat.OptionalRate(s.DecliningBalanceFactor, 4)))
            .ForMember(d => d.TotalExpectedUnits, o => o.MapFrom(s => AssetFormat.Money(s.TotalExpectedUnits)))
            .ForMember(d => d.ConsumedUnits, o => o.MapFrom(s => AssetFormat.Money(s.ConsumedUnits)))
            .ForMember(d => d.IncentiveRatePercent, o => o.MapFrom(s => AssetFormat.OptionalRate(s.IncentiveRatePercent, 4)))
            .ForMember(d => d.IncentiveTaxCreditTotal, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.IncentiveTaxCreditTotal)))
            .ForMember(d => d.IncentiveExtraDeductionBase, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.IncentiveExtraDeductionBase)))
            .ForMember(d => d.InsuredValue, o => o.MapFrom(s => AssetFormat.OptionalMoney(s.InsuredValue)))
            .ForMember(d => d.Specifications, o => o.MapFrom(s => AssetFormat.Json(s.SpecificationsJson)));
    }
}
