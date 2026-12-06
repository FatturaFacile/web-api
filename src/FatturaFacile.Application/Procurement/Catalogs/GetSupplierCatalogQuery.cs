// <copyright file="GetSupplierCatalogQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Gets a catalogue entry with its prices ("GET /procurement/catalogs/{id}").
/// </summary>
/// <param name="Id">The entry.</param>
public sealed record GetSupplierCatalogQuery(Guid Id) : IQuery<SupplierCatalogDto>;
