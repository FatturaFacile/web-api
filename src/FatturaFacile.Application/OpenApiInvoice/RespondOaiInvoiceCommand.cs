// <copyright file="RespondOaiInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Sends the buyer lifecycle status of a received French invoice.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Body">The request body.</param>
public sealed record RespondOaiInvoiceCommand(Guid Id, JsonObject Body) : IRequest<OaiInvoiceDto>;
