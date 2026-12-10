// <copyright file="SalesRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.BillingPlans;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Application.Sales.BoundedContext;
using FatturaFacile.Application.Sales.Commissions;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Application.Sales.CreditNotes;
using FatturaFacile.Application.Sales.DeclarationsOfIntent;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Application.Sales.PaymentImports;
using FatturaFacile.Application.Sales.QrBills;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Reminders;
using FatturaFacile.Application.Sales.Returns;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Sales;

/// <summary>
/// Registration of the sales services (the MediatR handlers and the validators are discovered by assembly scanning).
/// </summary>
public static class SalesRegistration
{
    /// <summary>
    /// Registers the shared sales document services (calendar, event recorder), the quote services, the sales order services and the delivery note services. The host
    /// registers the number series (<see cref="IDocumentSequence"/>) and the conversion gateway
    /// (<see cref="IQuoteConversionGateway"/>).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddSales(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ITenantCalendar, TenantCalendar>();
        _ = services.AddScoped<IDocumentEventRecorder, DocumentEventRecorder>();
        _ = services.AddScoped<InvoiceQrBillFactory>();
        _ = services.AddScoped<PaymentReminderStores>();
        _ = services.AddScoped<QuoteLineStore>();
        _ = services.AddScoped<QuoteCostVisibility>();
        _ = services.AddScoped<QuoteAssembler>();
        _ = services.AddScoped<QuoteLifecycleRules>();
        _ = services.AddScoped<QuoteReviser>();
        _ = services.AddScoped<QuoteConversionGuard>();
        _ = services.AddScoped<QuoteRoleGate>();
        _ = services.AddScoped<QuoteApprovalEvaluator>();
        _ = services.AddScoped<QuoteApprovalLadder>();
        _ = services.AddScoped<QuoteSignatureLinks>();
        _ = services.AddScoped<QuotePdfRenderer>();
        _ = services.AddScoped<SalesOrderLineStore>();
        _ = services.AddScoped<SalesOrderAssembler>();
        _ = services.AddScoped<SalesOrderRegistrar>();
        _ = services.AddScoped<SalesOrderTransitions>();
        _ = services.AddScoped<QuoteToSalesOrderConverter>();
        _ = services.AddScoped<DeliveryNoteLineStore>();
        _ = services.AddScoped<DeliveryNoteAssembler>();
        _ = services.AddScoped<DeliveryNoteRegistrar>();
        _ = services.AddScoped<DeliveryNoteDispatcher>();
        _ = services.AddScoped<SalesOrderShipper>();
        _ = services.AddScoped<QuoteToDeliveryNoteConverter>();
        _ = services.AddScoped<InvoiceLineStore>();
        _ = services.AddScoped<InvoiceAssembler>();
        _ = services.AddScoped<InvoiceExchangeRateFreezer>();
        _ = services.AddScoped<InvoiceInstallmentScheduler>();
        _ = services.AddScoped<DeclarationOfIntentConsumer>();
        _ = services.AddScoped<InvoiceEmission>();
        _ = services.AddScoped<IInvoiceJournalPoster, InvoiceJournalPoster>();
        _ = services.AddScoped<IInvoicePaymentJournalPoster, InvoicePaymentJournalPoster>();
        _ = services.AddScoped<WaitingInvoicePayments>();
        _ = services.AddScoped<InvoiceFiscalApplier>();
        _ = services.AddScoped<SalesInvoiceJournalLines>();
        _ = services.AddScoped<CreditNoteJournalLines>();
        _ = services.AddScoped<SelfInvoiceJournalLines>();
        _ = services.AddScoped<InvoiceIssuer>();
        _ = services.AddScoped<InvoiceCompletion>();
        _ = services.AddScoped<InvoiceBilling>();
        _ = services.AddScoped<SalesOrderInvoicer>();
        _ = services.AddScoped<DeliveryNoteInvoicer>();
        _ = services.AddScoped<DeferredInvoicer>();
        _ = services.AddScoped<DeferredInvoicingRun>();
        _ = services.AddScoped<BillingPlanAssembler>();
        _ = services.AddScoped<BillingPlanBuilder>();
        _ = services.AddScoped<BillingPlanItemInvoicer>();
        _ = services.AddScoped<QuoteToInvoiceConverter>();
        _ = services.AddScoped<SalesManagerGuard>();
        _ = services.AddScoped<SalesReturnAssembler>();
        _ = services.AddScoped<SalesReturnLineResolver>();
        _ = services.AddScoped<SalesReturnRegistrar>();
        _ = services.AddScoped<SalesReturnTransitions>();
        _ = services.AddScoped<SalesReturnCreditNoteIssuer>();
        _ = services.AddScoped<CorrectiveNoteIssuer>();
        _ = services.AddScoped<PaymentImportAssembler>();
        _ = services.AddScoped<PaymentImportMatcher>();
        _ = services.AddScoped<PaymentImportBooker>();
        _ = services.AddScoped<BlanketAgreementLineStore>();
        _ = services.AddScoped<BlanketAgreementRegistrar>();
        _ = services.AddScoped<BlanketAgreementAssembler>();
        _ = services.AddScoped<BlanketAgreementBalance>();
        _ = services.AddReceivables();
        _ = services.AddCommissions();
        _ = services.AddSalesBoundedContext();
        return services;
    }
}
