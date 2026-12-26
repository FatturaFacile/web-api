// <copyright file="CreateOaiEreportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Submits a transaction or payment report to the French e-reporting.</summary>
/// <param name="Body">The request body.</param>
public sealed record CreateOaiEreportCommand(JsonObject Body) : IRequest<OaiEreportDto>;
