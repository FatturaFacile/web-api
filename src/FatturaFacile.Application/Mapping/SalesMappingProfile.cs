// <copyright file="SalesMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Application.Sales.PaymentImports;
using FatturaFacile.Application.Sales.Pricing;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Application.Sales.Reminders;
using FatturaFacile.Application.Sales.Returns;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper profile of the sales features. The contact summary and the lines of a quote, an order, a delivery note or an invoice are filled by the
/// assemblers, so the entity mappings leave them empty.
/// </summary>
public sealed class SalesMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SalesMappingProfile"/> class.
    /// </summary>
    public SalesMappingProfile()
    {
        _ = CreateMap<QuoteItem, QuoteItemDto>()
            .ForCtorParam(nameof(QuoteItemDto.ConfigurationSnapshot), options => options.MapFrom(item => ConfigurationSnapshots.Parse(item.ConfigurationSnapshot)));
        _ = CreateMap<Quote, QuoteDto>()
            .ForCtorParam(nameof(QuoteDto.Contact), options => options.MapFrom(_ => (QuoteContactDto?)null))
            .ForCtorParam(nameof(QuoteDto.Items), options => options.MapFrom(_ => (IReadOnlyList<QuoteItemDto>?)null));
        _ = CreateMap<SalesOrderItem, SalesOrderItemDto>();
        _ = CreateMap<SalesOrder, SalesOrderDto>()
            .ForCtorParam(nameof(SalesOrderDto.CreditHoldId), options => options.MapFrom(_ => (Guid?)null))
            .ForCtorParam(nameof(SalesOrderDto.Contact), options => options.MapFrom(_ => (SalesOrderContactDto?)null))
            .ForCtorParam(nameof(SalesOrderDto.Items), options => options.MapFrom(_ => (IReadOnlyList<SalesOrderItemDto>?)null))
            .ForCtorParam(nameof(SalesOrderDto.ItemsCount), options => options.MapFrom(_ => (int?)null))
            .ForMember(order => order.Holds, options => options.Ignore());
        _ = CreateMap<DeliveryNoteItem, DeliveryNoteItemDto>();
        _ = CreateMap<DeliveryNote, DeliveryNoteDto>()
            .ForCtorParam(nameof(DeliveryNoteDto.Contact), options => options.MapFrom(_ => (DeliveryNoteContactDto?)null))
            .ForCtorParam(nameof(DeliveryNoteDto.Items), options => options.MapFrom(_ => (IReadOnlyList<DeliveryNoteItemDto>?)null));
        _ = CreateMap<InvoiceItem, InvoiceItemDto>();
        _ = CreateMap<Invoice, InvoiceDto>()
            .ForCtorParam(nameof(InvoiceDto.Contact), options => options.MapFrom(_ => (InvoiceContactDto?)null))
            .ForCtorParam(nameof(InvoiceDto.Items), options => options.MapFrom(_ => (IReadOnlyList<InvoiceItemDto>?)null));
        _ = CreateMap<InvoicePayment, InvoicePaymentDto>();
        _ = CreateMap<PaymentReminder, PaymentReminderDto>();
        _ = CreateMap<DiscountPolicyRule, DiscountPolicyRuleDto>();
        _ = CreateMap<DiscountPolicy, DiscountPolicyDto>()
            .ForCtorParam(nameof(DiscountPolicyDto.Rules), options => options.MapFrom(_ => (IReadOnlyList<DiscountPolicyRuleDto>)Array.Empty<DiscountPolicyRuleDto>()));
        _ = CreateMap<SalesReturnItem, SalesReturnItemDto>();
        _ = CreateMap<SalesReturn, SalesReturnDto>()
            .ForCtorParam(nameof(SalesReturnDto.Contact), options => options.MapFrom(_ => (SalesReturnContactDto?)null))
            .ForCtorParam(nameof(SalesReturnDto.Items), options => options.MapFrom(_ => (IReadOnlyList<SalesReturnItemDto>?)null));
        _ = CreateMap<PaymentImportLine, PaymentImportLineDto>();
        _ = CreateMap<PaymentImport, PaymentImportDto>()
            .ForCtorParam(nameof(PaymentImportDto.Lines), options => options.MapFrom(_ => (IReadOnlyList<PaymentImportLineDto>?)null));
    }
}
