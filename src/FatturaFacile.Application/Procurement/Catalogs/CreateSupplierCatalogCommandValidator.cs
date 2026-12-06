// <copyright file="CreateSupplierCatalogCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Validates the registration of a catalogue entry.
/// </summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="catalogs">The catalogue entries.</param>
public sealed class CreateSupplierCatalogCommandValidator(IRepository<Supplier> suppliers, IRepository<SupplierCatalog> catalogs)
    : SupplierCatalogValidator<CreateSupplierCatalogCommand>(c => c.Input, _ => null, suppliers, catalogs, creating: true);
