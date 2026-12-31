// <copyright file="OaiPaymentNotificationBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>The body of a payment notification.</summary>
/// <param name="InvoiceId">The invoice at OpenAPI.com.</param>
/// <param name="DocumentNumber">The document number.</param>
public sealed record OaiPaymentNotificationBody(string? InvoiceId, string? DocumentNumber);
