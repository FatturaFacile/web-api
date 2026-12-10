// <copyright file="ConvertCpqQuoteToInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Conversion;

/// <summary>
/// Converts an accepted quote into a sales invoice, whole or as a down payment; repeated, it returns the same invoice
/// ("POST /api/v1/cpq/quotes/{id}/convert-to-invoice").
/// </summary>
/// <param name="Id">The accepted revision.</param>
public sealed record ConvertCpqQuoteToInvoiceCommand(Guid Id) : ICommand<CpqInvoiceConversionDto>, ITransactionalRequest
{
    /// <summary>Gets the percentage of the net total to bill as a down payment, above 0 and up to 100; the whole quote when not sent.</summary>
    public Optional<decimal?> DownPaymentPercent { get; init; }
}
