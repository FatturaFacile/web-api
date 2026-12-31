// <copyright file="CreateOaiConfigurationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Registers a company at OpenAPI.com. The nested members are forwarded as sent.</summary>
/// <param name="Body">The request body.</param>
/// <param name="RequestBaseUrl">The address under which the API was reached.</param>
public sealed record CreateOaiConfigurationCommand(JsonObject Body, string RequestBaseUrl) : IRequest<OaiConfigurationDto>
{
    /// <summary>Describes the command without its personal data and credentials.</summary>
    /// <returns>The description.</returns>
    public override string ToString() => nameof(CreateOaiConfigurationCommand);
}
