// <copyright file="PurchasesMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Purchases;
using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Application.Purchases.GoodsReceipts;
using FatturaFacile.Application.Purchases.Orders;
using FatturaFacile.Application.Purchases.Requests;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper profile of the purchasing features. The supplier summary and the lines of an order or a receipt, and the
/// supplier name of a received document, are filled by the assemblers, so the entity mappings leave them empty.
/// </summary>
public sealed class PurchasesMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PurchasesMappingProfile"/> class.
    /// </summary>
    public PurchasesMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<PurchaseOrderItem, PurchaseOrderItemDto>();
        _ = CreateMap<PurchaseOrder, PurchaseOrderDto>()
            .ForCtorParam(nameof(PurchaseOrderDto.Supplier), options => options.MapFrom(_ => (PurchaseSupplierDto?)null))
            .ForCtorParam(nameof(PurchaseOrderDto.Items), options => options.MapFrom(_ => (IReadOnlyList<PurchaseOrderItemDto>?)null));
        _ = CreateMap<GoodsReceiptItem, GoodsReceiptItemDto>();
        _ = CreateMap<GoodsReceipt, GoodsReceiptDto>()
            .ForCtorParam(nameof(GoodsReceiptDto.Items), options => options.MapFrom(_ => (IReadOnlyList<GoodsReceiptItemDto>?)null));
        _ = CreateMap<PurchaseRequest, PurchaseRequestDto>();
        _ = CreateMap<SupplierCostRule, SupplierCostRuleDto>();
        _ = CreateMap<PassiveInvoiceLine, PassiveInvoiceLineDto>();
        _ = CreateMap<PassiveInvoice, PassiveInvoiceDto>()
            .ForCtorParam(nameof(PassiveInvoiceDto.SupplierName), options => options.MapFrom(_ => (string?)null));
    }
}
