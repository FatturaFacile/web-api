// <copyright file="BondedWarehousesMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.BondedWarehouses;
using FatturaFacile.Domain.BondedWarehouses;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// Mapping of the bonded warehouse entities to their views.
/// </summary>
public sealed class BondedWarehousesMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BondedWarehousesMappingProfile"/> class.
    /// </summary>
    public BondedWarehousesMappingProfile()
    {
        _ = CreateMap<CustomsWarehouseAuthorization, AuthorizationDto>()
            .ForMember(d => d.CguAvailableAmount, o => o.MapFrom(s => s.AvailablePlafond))
            .ForMember(d => d.CguUtilizationPercent, o => o.MapFrom(s => s.UtilizationPercent));
        _ = CreateMap<BondedMrnLot, MrnLotDto>()
            .ForMember(d => d.AuthorizationCode, o => o.Ignore())
            .ForMember(d => d.RegimeType, o => o.Ignore())
            .ForMember(d => d.Currency, o => o.Ignore())
            .ForMember(d => d.Discharges, o => o.Ignore());
        _ = CreateMap<CustomsDischargeMovement, DischargeMovementDto>();
        _ = CreateMap<CguLedgerEntry, CguLedgerDto>();
        _ = CreateMap<VatDepotRegisterEntry, VatRegisterDto>();
        _ = CreateMap<AeoComplianceAudit, AeoAuditDto>();
        _ = CreateMap<BondedMrnLotProposal, MrnLotProposalDto>()
            .ForMember(d => d.MrnNumber, o => o.MapFrom(s => s.Mrn));
    }
}
