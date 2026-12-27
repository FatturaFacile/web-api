// <copyright file="OaiInvoiceXmlBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>A FatturaPA XML to validate or transmit.</summary>
/// <param name="Xml">The document.</param>
/// <param name="LocalInvoiceId">The reference to a document of this application.</param>
/// <param name="SendNow">Whether to transmit during the request.</param>
/// <param name="SignatureUser">The user of the signature service.</param>
/// <param name="SignaturePassword">The password of the signature service.</param>
public sealed record OaiInvoiceXmlBody(string? Xml, string? LocalInvoiceId, bool? SendNow, string? SignatureUser, string? SignaturePassword);
