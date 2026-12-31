// <copyright file="RefreshOaiInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Reads an invoice again from the service.</summary>
/// <param name="Id">The identifier.</param>
public sealed record RefreshOaiInvoiceCommand(Guid Id) : IRequest<OaiInvoiceDto>;
