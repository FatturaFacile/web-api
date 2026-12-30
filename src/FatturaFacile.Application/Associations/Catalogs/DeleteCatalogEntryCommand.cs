// <copyright file="DeleteCatalogEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>Deletes an entry of a catalog.</summary>
/// <param name="Catalog">The catalog name.</param>
/// <param name="Id">The entry.</param>
public sealed record DeleteCatalogEntryCommand(string Catalog, Guid Id) : IRequest;
