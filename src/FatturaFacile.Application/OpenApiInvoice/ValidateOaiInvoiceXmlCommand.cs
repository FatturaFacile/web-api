// <copyright file="ValidateOaiInvoiceXmlCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates a FatturaPA XML at the service, without transmitting it.</summary>
/// <param name="Xml">The document.</param>
public sealed record ValidateOaiInvoiceXmlCommand(string? Xml) : IRequest<OaiInvoiceXmlCheckDto>;
