// <copyright file="OpenInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// An invoice that is not fully paid, as the reconciliation sees it.
/// </summary>
/// <param name="Id">The invoice.</param>
/// <param name="Number">The invoice number.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="Date">The date of the invoice.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Open">The amount still to pay.</param>
/// <param name="CustomerName">The company name of the customer, or the last name of a person.</param>
public sealed record OpenInvoice(Guid Id, string Number, Guid ContactId, DateOnly Date, string Currency, decimal Open, string CustomerName);
