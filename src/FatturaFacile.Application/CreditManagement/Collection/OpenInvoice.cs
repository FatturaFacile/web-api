// <copyright file="OpenInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Collection;

/// <summary>An issued invoice of a customer with something still to collect, as the collection side reads it.</summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="Number">The number of the invoice.</param>
/// <param name="DueOn">The earliest due date of its open installments.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Outstanding">What is still due on the invoice.</param>
public sealed record OpenInvoice(Guid InvoiceId, Guid CustomerId, string Number, DateOnly DueOn, string Currency, decimal Outstanding);
