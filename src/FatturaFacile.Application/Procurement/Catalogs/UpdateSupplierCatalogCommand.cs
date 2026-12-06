// <copyright file="UpdateSupplierCatalogCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Changes the fields that were sent of a catalogue entry ("PUT /procurement/catalogs/{id}"); the supplier cannot change.
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="Input">The fields to change.</param>
public sealed record UpdateSupplierCatalogCommand(Guid Id, SupplierCatalogInput Input) : ICommand<SupplierCatalogDto>, ITransactionalRequest;
