// <copyright file="UpdateCatalogEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using MediatR;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>Updates an entry of a catalog.</summary>
/// <param name="Catalog">The catalog name.</param>
/// <param name="Id">The entry.</param>
/// <param name="Payload">The fields to change.</param>
public sealed record UpdateCatalogEntryCommand(string Catalog, Guid Id, JsonElement Payload) : IRequest<IReadOnlyDictionary<string, object?>>;
