// <copyright file="CreateSupplierCatalogCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Adds an item to the catalogue of a supplier ("POST /procurement/catalogs").
/// </summary>
/// <param name="Input">The entry fields.</param>
public sealed record CreateSupplierCatalogCommand(SupplierCatalogInput Input) : ICommand<SupplierCatalogDto>, ITransactionalRequest;
