// <copyright file="DiscardOaiStoreCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Discards an Italian store and its PEM.</summary>
/// <param name="StoreId">The store at OpenAPI.com.</param>
/// <param name="Reason">Why it is decommissioned.</param>
public sealed record DiscardOaiStoreCommand(string StoreId, string? Reason) : IRequest<JsonElement>;
