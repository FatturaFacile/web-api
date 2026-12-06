// <copyright file="UpdateSupplierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Validates the update of a supplier.
/// </summary>
/// <param name="categories">The supplier categories.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="directory">The supplier directory.</param>
public sealed class UpdateSupplierCommandValidator(IRepository<SupplierCategory> categories, IRepository<Contact> contacts, ISupplierDirectory directory)
    : SupplierValidator<UpdateSupplierCommand>(c => c.Input, categories, contacts, directory, creating: false);
