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
    }
}
