// <copyright file="BuyingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Requisitions;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// Maps the requisition and RFQ entities to their DTOs.
/// </summary>
public sealed class BuyingMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BuyingMappingProfile"/> class.
    /// </summary>
    public BuyingMappingProfile()
    {
        _ = CreateMap<PurchaseRequisitionLine, RequisitionLineDto>()
            .ForMember(d => d.CostCenterCode, o => o.Ignore())
            .ForMember(d => d.CostCenterName, o => o.Ignore())
            .ForMember(d => d.ProjectName, o => o.Ignore());
        _ = CreateMap<RequisitionApprovalLog, RequisitionApprovalLogDto>();
        _ = CreateMap<RequisitionDocumentLink, RequisitionDocumentLinkDto>();
    }
}
