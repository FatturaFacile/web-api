// <copyright file="PreviewSdiHtmlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// The stored file of an invoice, or one built on the spot, as HTML.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record PreviewSdiHtmlQuery(Guid InvoiceId) : IRequest<string>;
