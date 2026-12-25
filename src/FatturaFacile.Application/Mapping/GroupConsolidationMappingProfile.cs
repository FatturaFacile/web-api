// <copyright file="GroupConsolidationMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.GroupConsolidation;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the group consolidation entities to their DTOs.</summary>
public sealed class GroupConsolidationMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="GroupConsolidationMappingProfile"/> class.</summary>
    public GroupConsolidationMappingProfile()
    {
        _ = CreateMap<GroupPerimeter, PerimeterDto>()
            .ForMember(d => d.FxTolerance, o => o.MapFrom(s => AccrualAmounts.Text4(s.FxTolerance)))
            .ForMember(d => d.InTransitTolerance, o => o.MapFrom(s => AccrualAmounts.Text4(s.InTransitTolerance)))
            .ForMember(d => d.NodesCount, o => o.Ignore());
        _ = CreateMap<OwnershipNode, NodeDto>()
            .ForMember(d => d.IsExternal, o => o.MapFrom(s => s.CompanyTenantId == null))
            .ForMember(d => d.DirectOwnershipPct, o => o.MapFrom(s => AccrualAmounts.Text4(s.DirectOwnershipPct)))
            .ForMember(d => d.AcquisitionCost, o => o.MapFrom(s => AccrualAmounts.Text4(s.AcquisitionCost)))
            .ForMember(d => d.NetEquityAtAcquisition, o => o.MapFrom(s => AccrualAmounts.Text4(s.NetEquityAtAcquisition)))
            .ForMember(d => d.FairValueStepup, o => o.MapFrom(s => AccrualAmounts.Text4(s.FairValueStepup)))
            .ForMember(d => d.TaxRatePct, o => o.MapFrom(s => AccrualAmounts.Text4(s.TaxRatePct)))
            .ForMember(d => d.EffectiveOwnershipPct, o => o.Ignore())
            .ForMember(d => d.NciPct, o => o.Ignore())
            .ForMember(d => d.HasPackage, o => o.Ignore())
            .ForMember(d => d.PackageSource, o => o.Ignore())
            .ForMember(d => d.PackageBalanced, o => o.Ignore())
            .ForMember(d => d.Children, o => o.Ignore());
        _ = CreateMap<PerimeterExchangeRate, ExchangeRateDto>()
            .ForMember(d => d.Rate, o => o.MapFrom(s => AccrualAmounts.Text8(s.Rate)));
        CreatePackageMaps();
        CreateJournalMaps();
    }

    private void CreatePackageMaps()
    {
        _ = CreateMap<PerimeterAccountMapping, AccountMappingDto>();
        _ = CreateMap<ReportingPackageLine, PackageLineDto>()
            .ForMember(d => d.Debit, o => o.MapFrom(s => AccrualAmounts.Text4(s.Debit)))
            .ForMember(d => d.Credit, o => o.MapFrom(s => AccrualAmounts.Text4(s.Credit)))
            .ForMember(d => d.Balance, o => o.MapFrom(s => AccrualAmounts.Text4(s.Balance)))
            .ForMember(d => d.OpeningBalance, o => o.MapFrom(s => s.OpeningBalance == null ? null : AccrualAmounts.Text4(s.OpeningBalance.Value)));
        _ = CreateMap<ReportingPackage, PackageDto>()
            .ForMember(d => d.TotalDebit, o => o.MapFrom(s => AccrualAmounts.Text4(s.TotalDebit)))
            .ForMember(d => d.TotalCredit, o => o.MapFrom(s => AccrualAmounts.Text4(s.TotalCredit)))
            .ForMember(d => d.Lines, o => o.Ignore());
        _ = CreateMap<CurrencyTranslationRun, TranslationDto>()
            .ForMember(d => d.ClosingRate, o => o.MapFrom(s => AccrualAmounts.Text8(s.ClosingRate)))
            .ForMember(d => d.AverageRate, o => o.MapFrom(s => AccrualAmounts.Text8(s.AverageRate)))
            .ForMember(d => d.HistoricalRate, o => o.MapFrom(s => AccrualAmounts.Text8(s.HistoricalRate)))
            .ForMember(d => d.OpeningRate, o => o.MapFrom(s => s.OpeningRate == null ? null : AccrualAmounts.Text8(s.OpeningRate.Value)))
            .ForMember(d => d.AssetsTranslated, o => o.MapFrom(s => AccrualAmounts.Text4(s.AssetsTranslated)))
            .ForMember(d => d.LiabilitiesTranslated, o => o.MapFrom(s => AccrualAmounts.Text4(s.LiabilitiesTranslated)))
            .ForMember(d => d.EquityTranslated, o => o.MapFrom(s => AccrualAmounts.Text4(s.EquityTranslated)))
            .ForMember(d => d.NetIncomeTranslated, o => o.MapFrom(s => AccrualAmounts.Text4(s.NetIncomeTranslated)))
            .ForMember(d => d.NetAssetsClosing, o => o.MapFrom(s => AccrualAmounts.Text4(s.NetAssetsClosing)))
            .ForMember(d => d.Cta, o => o.MapFrom(s => AccrualAmounts.Text4(s.Cta)))
            .ForMember(d => d.NodeName, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore());
    }

    private void CreateJournalMaps()
    {
        _ = CreateMap<EliminationJournalLine, JournalLineDto>()
            .ForMember(d => d.Debit, o => o.MapFrom(s => AccrualAmounts.Text4(s.Debit)))
            .ForMember(d => d.Credit, o => o.MapFrom(s => AccrualAmounts.Text4(s.Credit)))
            .ForMember(d => d.FxRate, o => o.MapFrom(s => s.FxRate == null ? null : AccrualAmounts.Text8(s.FxRate.Value)));
        _ = CreateMap<EliminationJournal, JournalDto>()
            .ForMember(d => d.DescriptionParams, o => o.Ignore())
            .ForMember(d => d.TotalDebit, o => o.Ignore())
            .ForMember(d => d.TotalCredit, o => o.Ignore())
            .ForMember(d => d.LinesCount, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore());
    }
}
