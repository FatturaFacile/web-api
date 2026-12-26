// <copyright file="UpdateOaiStoreCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Replaces the cash registers of an Italian store.</summary>
/// <param name="Id">The configuration.</param>
/// <param name="StoreId">The store at OpenAPI.com.</param>
/// <param name="Body">The request body.</param>
public sealed record UpdateOaiStoreCommand(Guid Id, string StoreId, JsonObject Body) : IRequest<OaiConfigurationDto>;
