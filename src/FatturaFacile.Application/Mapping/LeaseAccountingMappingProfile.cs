// <copyright file="LeaseAccountingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Application.LeaseAccounting.Contracts;
using FatturaFacile.Application.LeaseAccounting.Measurement;
using FatturaFacile.Domain.LeaseAccounting;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the lease accounting module.</summary>
public sealed class LeaseAccountingMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="LeaseAccountingMappingProfile"/> class.</summary>
    public LeaseAccountingMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<LeaseContract, LeaseContractDto>()
            .ForMember(d => d.PaymentAmount, o => o.MapFrom(s => LeaseMoney.Text(s.PaymentAmount)))
            .ForMember(d => d.EscalationRatePercent, o => o.MapFrom(s => LeaseMoney.Rate(s.EscalationRatePercent)))
            .ForMember(d => d.IncrementalBorrowingRatePercent, o => o.MapFrom(s => LeaseMoney.Rate(s.IncrementalBorrowingRatePercent)))
            .ForMember(d => d.InitialDirectCosts, o => o.MapFrom(s => LeaseMoney.Text(s.InitialDirectCosts)))
            .ForMember(d => d.IncentivesReceived, o => o.MapFrom(s => LeaseMoney.Text(s.IncentivesReceived)))
            .ForMember(d => d.PurchaseOptionPrice, o => o.MapFrom(s => LeaseMoney.OptionalText(s.PurchaseOptionPrice)))
            .ForMember(d => d.UnderlyingAssetValue, o => o.MapFrom(s => LeaseMoney.OptionalText(s.UnderlyingAssetValue)))
            .ForMember(d => d.EffectiveTermMonths, o => o.MapFrom(s => LeaseMeasurer.EffectiveTerm(s)))
            .ForMember(d => d.Versions, o => o.Ignore());
        _ = CreateMap<LeaseScheduleVersion, LeaseVersionDto>()
            .ForMember(d => d.DiscountRatePercent, o => o.MapFrom(s => LeaseMoney.Rate(s.DiscountRatePercent)))
            .ForMember(d => d.PaymentAmount, o => o.MapFrom(s => LeaseMoney.Text(s.PaymentAmount)))
            .ForMember(d => d.LiabilityBefore, o => o.MapFrom(s => LeaseMoney.Text(s.LiabilityBefore)))
            .ForMember(d => d.LiabilityAfter, o => o.MapFrom(s => LeaseMoney.Text(s.LiabilityAfter)))
            .ForMember(d => d.RouBefore, o => o.MapFrom(s => LeaseMoney.Text(s.RouBefore)))
            .ForMember(d => d.RouAfter, o => o.MapFrom(s => LeaseMoney.Text(s.RouAfter)))
            .ForMember(d => d.LiabilityAdjustment, o => o.MapFrom(s => LeaseMoney.Text(s.LiabilityAdjustment)))
            .ForMember(d => d.RouAdjustment, o => o.MapFrom(s => LeaseMoney.Text(s.RouAdjustment)))
            .ForMember(d => d.ResultAmount, o => o.MapFrom(s => LeaseMoney.Text(s.ResultAmount)))
            .ForMember(d => d.TotalUndiscounted, o => o.MapFrom(s => LeaseMoney.Text(s.TotalUndiscounted)));
        _ = CreateMap<LeaseScheduleLine, LeaseLineDto>()
            .ForMember(d => d.OpeningLiability, o => o.MapFrom(s => LeaseMoney.Text(s.OpeningLiability)))
            .ForMember(d => d.Payment, o => o.MapFrom(s => LeaseMoney.Text(s.Payment)))
            .ForMember(d => d.Interest, o => o.MapFrom(s => LeaseMoney.Text(s.Interest)))
            .ForMember(d => d.Principal, o => o.MapFrom(s => LeaseMoney.Text(s.Principal)))
            .ForMember(d => d.ClosingLiability, o => o.MapFrom(s => LeaseMoney.Text(s.ClosingLiability)))
            .ForMember(d => d.RouOpening, o => o.MapFrom(s => LeaseMoney.Text(s.RouOpening)))
            .ForMember(d => d.Depreciation, o => o.MapFrom(s => LeaseMoney.Text(s.Depreciation)))
            .ForMember(d => d.RouClosing, o => o.MapFrom(s => LeaseMoney.Text(s.RouClosing)));
    }
}
