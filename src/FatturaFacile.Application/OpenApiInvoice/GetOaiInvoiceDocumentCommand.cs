// <copyright file="GetOaiInvoiceDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Gets the XML or the courtesy PDF of an invoice; an XML read from the service is kept.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Format">"xml" or "pdf".</param>
public sealed record GetOaiInvoiceDocumentCommand(Guid Id, string Format) : IRequest<OaiFileDto>;
