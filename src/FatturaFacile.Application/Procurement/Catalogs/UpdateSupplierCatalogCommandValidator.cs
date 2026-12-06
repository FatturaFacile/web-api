// <copyright file="UpdateSupplierCatalogCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Validates the update of a catalogue entry.
/// </summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="catalogs">The catalogue entries.</param>
public sealed class UpdateSupplierCatalogCommandValidator(IRepository<Supplier> suppliers, IRepository<SupplierCatalog> catalogs)
    : SupplierCatalogValidator<UpdateSupplierCatalogCommand>(c => c.Input, c => c.Id, suppliers, catalogs, creating: false);
