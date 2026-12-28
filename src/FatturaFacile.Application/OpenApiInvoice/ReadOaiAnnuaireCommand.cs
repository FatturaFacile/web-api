// <copyright file="ReadOaiAnnuaireCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Reads the Annuaire registration of a French company and keeps it on the configuration.</summary>
/// <param name="Id">The configuration.</param>
public sealed record ReadOaiAnnuaireCommand(Guid Id) : IRequest<JsonElement>;
