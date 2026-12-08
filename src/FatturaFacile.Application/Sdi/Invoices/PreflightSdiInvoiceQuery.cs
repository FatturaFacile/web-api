// <copyright file="PreflightSdiInvoiceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// Builds the file of an invoice and runs the schema and congruity checks, changing nothing.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record PreflightSdiInvoiceQuery(Guid InvoiceId) : IRequest<SdiPreflightDto>;
