// <copyright file="FatturaPaSourceRepositories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// The repositories the FatturaPA source of an invoice is read from.
/// </summary>
/// <param name="Invoices">The sales invoices.</param>
/// <param name="Items">The invoice lines.</param>
/// <param name="Installments">The payment schedules.</param>
/// <param name="Tenants">The tenants.</param>
/// <param name="Contacts">The contacts.</param>
/// <param name="Addresses">The contact addresses.</param>
/// <param name="PassiveInvoices">The supplier invoices.</param>
/// <param name="Declarations">The declarations of intent.</param>
/// <param name="DeliveryNotes">The delivery notes.</param>
/// <param name="DeliveryNoteItems">The delivery note lines.</param>
public sealed record FatturaPaSourceRepositories(
    IRepository<Invoice> Invoices,
    IRepository<InvoiceItem> Items,
    IRepository<InvoiceInstallment> Installments,
    IRepository<Tenant> Tenants,
    IRepository<Contact> Contacts,
    IRepository<ContactAddress> Addresses,
    IRepository<PassiveInvoice> PassiveInvoices,
    IRepository<DeclarationOfIntent> Declarations,
    IRepository<DeliveryNote> DeliveryNotes,
    IRepository<DeliveryNoteItem> DeliveryNoteItems);
