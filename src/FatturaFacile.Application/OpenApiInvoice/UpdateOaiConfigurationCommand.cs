// <copyright file="UpdateOaiConfigurationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Changes a company configuration at OpenAPI.com.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Body">The request body.</param>
public sealed record UpdateOaiConfigurationCommand(Guid Id, JsonObject Body) : IRequest<OaiConfigurationDto>
{
    /// <summary>Describes the command without its personal data and credentials.</summary>
    /// <returns>The description.</returns>
    public override string ToString() => nameof(UpdateOaiConfigurationCommand);
}
