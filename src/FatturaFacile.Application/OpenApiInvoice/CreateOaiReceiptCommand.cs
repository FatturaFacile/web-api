// <copyright file="CreateOaiReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Issues a receipt or e-receipt.</summary>
/// <param name="Segment">The URL segment of the kind.</param>
/// <param name="Body">The request body.</param>
public sealed record CreateOaiReceiptCommand(string Segment, JsonObject Body) : IRequest<OaiReceiptResultDto>;
