// <copyright file="GenerateSupplierIntegrationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;

namespace FatturaFacile.Application.Sdi.Integration;

/// <summary>
/// Creates the TD16, TD17, TD18 or TD19 integration self-invoice of a received invoice.
/// </summary>
/// <param name="Id">The received invoice.</param>
/// <param name="SupplyKind">"goods" or "services".</param>
/// <param name="Date">The date of the self-invoice, today when not given.</param>
/// <param name="TaxRate">The VAT rate, 22 when not given.</param>
/// <param name="VatNature">The VAT nature.</param>
/// <param name="Description">The description of the line.</param>
/// <param name="Notes">The notes.</param>
public sealed record GenerateSupplierIntegrationCommand(
    Guid Id,
    string? SupplyKind,
    DateOnly? Date,
    decimal? TaxRate,
    string? VatNature,
    string? Description,
    string? Notes) : ICommand<InvoiceDto>, ITransactionalRequest;
