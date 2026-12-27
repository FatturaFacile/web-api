// <copyright file="SendOaiItalianInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Transmits a FatturaPA XML to the SDI: queued, or at once when asked or when signature credentials travel with it.</summary>
/// <param name="Xml">The document.</param>
/// <param name="LocalInvoiceId">The reference to a document of this application.</param>
/// <param name="SendNow">Whether to transmit during the request.</param>
/// <param name="SignatureUser">The user of the signature service.</param>
/// <param name="SignaturePassword">The password of the signature service.</param>
public sealed record SendOaiItalianInvoiceCommand(string? Xml, string? LocalInvoiceId, bool? SendNow, string? SignatureUser, string? SignaturePassword)
    : IRequest<OaiInvoiceSendResultDto>;
