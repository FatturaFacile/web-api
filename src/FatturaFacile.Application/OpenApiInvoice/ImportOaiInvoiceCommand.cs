// <copyright file="ImportOaiInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Records an Italian invoice issued or received elsewhere, without a transmission.</summary>
/// <param name="Body">The request body.</param>
public sealed record ImportOaiInvoiceCommand(JsonObject Body) : IRequest<OaiInvoiceDto>;
