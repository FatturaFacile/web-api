// <copyright file="CreateSupplierTermCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the creation of a cash-discount agreement.
/// </summary>
/// <param name="contacts">The suppliers (tenant scoped).</param>
public sealed class CreateSupplierTermCommandValidator(IRepository<Contact> contacts)
    : SupplierTermValidator<CreateSupplierTermCommand>(c => c.Input, contacts, creating: true);
