// <copyright file="NotifyOaiPaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Tells the French platform an invoice was paid.</summary>
/// <param name="InvoiceId">The invoice at OpenAPI.com.</param>
/// <param name="DocumentNumber">The document number.</param>
public sealed record NotifyOaiPaymentCommand(string? InvoiceId, string? DocumentNumber) : IRequest<OaiEreportDto>;
