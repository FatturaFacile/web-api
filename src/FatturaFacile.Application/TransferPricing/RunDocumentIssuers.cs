// <copyright file="RunDocumentIssuers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.CreditNotes;
using FatturaFacile.Application.Sales.Invoices;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The issuers of the sales documents of a run.</summary>
/// <param name="Invoices">The invoice issuer.</param>
/// <param name="Notes">The credit note issuer.</param>
public sealed record RunDocumentIssuers(InvoiceIssuer Invoices, CorrectiveNoteIssuer Notes);
