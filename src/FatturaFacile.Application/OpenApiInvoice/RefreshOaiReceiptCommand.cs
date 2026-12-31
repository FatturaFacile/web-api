// <copyright file="RefreshOaiReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Reads a receipt again from the service.</summary>
/// <param name="Segment">The URL segment of the kind.</param>
/// <param name="Id">The identifier.</param>
public sealed record RefreshOaiReceiptCommand(string Segment, Guid Id) : IRequest<OaiReceiptDto>;
