// <copyright file="CreateCatalogEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using MediatR;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>Creates an entry of a catalog.</summary>
/// <param name="Catalog">The catalog name.</param>
/// <param name="Payload">The fields.</param>
public sealed record CreateCatalogEntryCommand(string Catalog, JsonElement Payload) : IRequest<IReadOnlyDictionary<string, object?>>;
