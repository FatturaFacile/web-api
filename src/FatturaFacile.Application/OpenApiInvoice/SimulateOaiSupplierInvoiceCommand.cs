// <copyright file="SimulateOaiSupplierInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Sandbox: makes a supplier invoice arrive for a fiscal identifier.</summary>
/// <param name="FiscalId">The receiving fiscal identifier.</param>
/// <param name="Invoice">The optional FatturaPA XML to deliver.</param>
public sealed record SimulateOaiSupplierInvoiceCommand(string? FiscalId, string? Invoice) : IRequest<OaiInvoiceDto>;
