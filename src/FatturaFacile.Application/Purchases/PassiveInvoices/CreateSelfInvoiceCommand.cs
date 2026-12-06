// <copyright file="CreateSelfInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Issues the integration or self-invoice of a received supplier invoice ("POST
/// /api/v1/purchases/passive-invoices/{id}/self-invoice"): the supplier stays the counterparty, the received document is the
/// reference, and its taxable becomes the only line, with the VAT the tenant has to account for.
/// </summary>
/// <param name="Id">The received document.</param>
/// <param name="DocumentType">The FatturaPA document type of the self-invoice (TD16 to TD21, TD28, TD29...).</param>
/// <param name="Date">The date of the self-invoice.</param>
/// <param name="TaxRate">The VAT rate the tenant accounts for; zero requires a VAT nature.</param>
/// <param name="VatNature">The VAT nature code, or <see langword="null"/>.</param>
/// <param name="Description">The description of the line, or <see langword="null"/> for the description of the type.</param>
/// <param name="Notes">The notes, or <see langword="null"/>.</param>
public sealed record CreateSelfInvoiceCommand(Guid Id, string? DocumentType, DateOnly? Date, decimal? TaxRate, string? VatNature, string? Description, string? Notes)
    : ICommand<InvoiceDto>, ITransactionalRequest;
