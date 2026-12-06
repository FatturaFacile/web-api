// <copyright file="AddSupplierPriceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Adds a price to the list of a catalogue entry ("POST /procurement/catalogs/{id}/prices").
/// </summary>
/// <param name="CatalogId">The entry.</param>
/// <param name="Input">The price fields.</param>
public sealed record AddSupplierPriceCommand(Guid CatalogId, SupplierPriceInput Input) : ICommand<SupplierPriceDto>, ITransactionalRequest;
