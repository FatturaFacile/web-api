// <copyright file="VoidOaiReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Cancels (voids) a receipt or e-receipt.</summary>
/// <param name="Segment">The URL segment of the kind.</param>
/// <param name="Id">The identifier.</param>
public sealed record VoidOaiReceiptCommand(string Segment, Guid Id) : IRequest<OaiReceiptResultDto>;
