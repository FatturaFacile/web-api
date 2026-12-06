// <copyright file="UpdateSupplierTermCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the update of a cash-discount agreement.
/// </summary>
/// <param name="contacts">The suppliers (tenant scoped).</param>
public sealed class UpdateSupplierTermCommandValidator(IRepository<Contact> contacts)
    : SupplierTermValidator<UpdateSupplierTermCommand>(c => c.Input, contacts, creating: false);
