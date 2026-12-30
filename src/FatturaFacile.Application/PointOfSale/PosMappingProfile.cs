// <copyright file="PosMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The mapping of the point of sale.</summary>
public sealed class PosMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="PosMappingProfile"/> class.</summary>
    public PosMappingProfile()
    {
        _ = CreateMap<PosTerminal, PosTerminalDto>()
            .ForMember(d => d.DefaultPriceListId, o => o.MapFrom(s => s.PriceListId))
            .ForMember(d => d.AllowOfflineMode, o => o.MapFrom(s => s.OfflineEnabled))
            .ForMember(d => d.Settings, o => o.Ignore())
            .ForMember(d => d.OpenSessionId, o => o.Ignore());
        _ = CreateMap<PosSession, PosSessionDto>()
            .ForMember(d => d.CashierUserId, o => o.MapFrom(s => s.UserId))
            .ForMember(d => d.OpeningCashFloat, o => o.MapFrom(s => s.OpeningFloat))
            .ForMember(d => d.ExpectedClosingCash, o => o.Ignore())
            .ForMember(d => d.CountedClosingCash, o => o.Ignore())
            .ForMember(d => d.CashDifferenceAmount, o => o.Ignore())
            .ForMember(d => d.OrdersCount, o => o.Ignore());
        _ = CreateMap<PosCashMovement, PosCashMovementDto>();
        _ = CreateMap<PosOrderLine, PosOrderLineDto>();
        _ = CreateMap<PosPaymentLine, PosPaymentDto>();
        _ = CreateMap<PosOrder, PosOrderDto>()
            .ForMember(d => d.PayableTotal, o => o.Ignore())
            .ForMember(d => d.ConflictDetails, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore())
            .ForMember(d => d.Payments, o => o.Ignore())
            .ForMember(d => d.Invoice, o => o.Ignore());
    }
}
