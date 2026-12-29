// <copyright file="CreateInvoiceFromQuoteInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>How to make an invoice of a quote.</summary>
public sealed class CreateInvoiceFromQuoteInput
{
    /// <summary>Gets the day of the user, the date of the invoice; today of the server when omitted.</summary>
    public DateOnly? Date { get; init; }
}
