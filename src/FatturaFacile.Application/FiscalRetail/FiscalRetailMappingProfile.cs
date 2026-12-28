// <copyright file="FiscalRetailMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The mapping of fiscal retail.</summary>
public sealed class FiscalRetailMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="FiscalRetailMappingProfile"/> class.</summary>
    public FiscalRetailMappingProfile()
    {
        _ = CreateMap<CommercialDocument, CommercialDocumentDto>().ForMember(d => d.Lines, o => o.Ignore());
        _ = CreateMap<CommercialDocumentLine, CommercialDocumentLineDto>();
        _ = CreateMap<DailyCorrispettivo, CorrispettiviRowDto>();
        _ = CreateMap<RetailGiftCard, GiftCardDto>();
        _ = CreateMap<RetailPromotion, RetailPromotionDto>()
            .ForMember(d => d.Weekdays, o => o.MapFrom(s => RetailPromotionWeekdays.Parse(s.Weekdays)));
        _ = CreateMap<RetailStockReservation, RetailStockReservationDto>();
        _ = CreateMap<RetailReturn, RetailReturnDto>().ForMember(d => d.Lines, o => o.Ignore());
        _ = CreateMap<RetailReturnLine, RetailReturnLineDto>();
        _ = CreateMap<PosTerminal, RetailTerminalDto>()
            .ForMember(d => d.PaymentMethods, o => o.MapFrom(s => RetailTerminalMethods.Split(s.PaymentMethods)));
        _ = CreateMap<RetailSyncConflict, RetailSyncConflictDto>()
            .ForMember(d => d.Payload, o => o.MapFrom(s => RetailSyncPayload.Element(s.PayloadJson)));
    }
}
