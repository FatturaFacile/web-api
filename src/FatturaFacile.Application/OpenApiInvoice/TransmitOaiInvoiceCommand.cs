// <copyright file="TransmitOaiInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Transmits a queued invoice, if this worker wins the claim.</summary>
/// <param name="Id">The invoice.</param>
public sealed record TransmitOaiInvoiceCommand(Guid Id) : IRequest<bool>;
