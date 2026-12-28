// <copyright file="UpdateOaiAnnuaireCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Registers a French company at the directory with the mandate of its signatory.</summary>
/// <param name="Id">The configuration.</param>
/// <param name="Body">The request body.</param>
public sealed record UpdateOaiAnnuaireCommand(Guid Id, JsonObject Body) : IRequest<JsonElement>
{
    /// <summary>Describes the command without its personal data and mandate.</summary>
    /// <returns>The description.</returns>
    public override string ToString() => nameof(UpdateOaiAnnuaireCommand);
}
