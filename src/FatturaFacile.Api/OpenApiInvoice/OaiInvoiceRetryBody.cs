// <copyright file="OaiInvoiceRetryBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>The optional body of a retry.</summary>
/// <param name="ConfirmNotDelivered">Whether the caller checked that OpenAPI.com does not hold the document.</param>
public sealed record OaiInvoiceRetryBody(bool? ConfirmNotDelivered);
