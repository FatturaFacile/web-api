// <copyright file="RunOaiStoreActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Runs and journals an action of an Italian store.</summary>
/// <param name="StoreId">The store at OpenAPI.com.</param>
/// <param name="Action">The action.</param>
/// <param name="Body">The request body.</param>
public sealed record RunOaiStoreActionCommand(string StoreId, string Action, JsonObject Body) : IRequest<OaiStoreEventDto>;
