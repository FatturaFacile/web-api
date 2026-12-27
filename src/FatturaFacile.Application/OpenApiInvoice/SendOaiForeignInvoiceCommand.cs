// <copyright file="SendOaiForeignInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Queues an invoice for the FR, DE, BE or worldwide endpoint.</summary>
/// <param name="Country">The country.</param>
/// <param name="Body">The request body.</param>
public sealed record SendOaiForeignInvoiceCommand(string Country, JsonObject Body) : IRequest<OaiInvoiceDto>;
