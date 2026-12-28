// <copyright file="InvoiceRetailSaleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Turns a till sale into an invoice for a customer. Asking again returns the invoice already issued.</summary>
/// <param name="ContactId">The customer.</param>
/// <param name="Simplified">A simplified invoice, which is not supported and is refused.</param>
public sealed record InvoiceRetailSaleCommand(Guid? ContactId, bool? Simplified = null) : IRequest<RetailSaleInvoiceDto>
{
    /// <summary>Gets the sale, taken from the route.</summary>
    [JsonIgnore]
    public Guid PosSaleId { get; init; }
}
