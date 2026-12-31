// <copyright file="TestOaiConnectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Lists the configurations of every enabled country and records reachability, authentication and latency.</summary>
/// <param name="RequestBaseUrl">The address under which the API was reached.</param>
public sealed record TestOaiConnectionCommand(string RequestBaseUrl) : IRequest<OaiConnectionTestDto>;
