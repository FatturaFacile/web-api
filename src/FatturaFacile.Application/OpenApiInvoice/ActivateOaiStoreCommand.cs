// <copyright file="ActivateOaiStoreCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Activates an Italian store again.</summary>
/// <param name="StoreId">The store at OpenAPI.com.</param>
/// <param name="Years">The years of activation.</param>
public sealed record ActivateOaiStoreCommand(string StoreId, int? Years) : IRequest<JsonElement>;
