// <copyright file="CreatePayableBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the creation of a batch: the invoices are required and the credit note list must be present.
/// </summary>
/// <param name="contacts">The suppliers (tenant scoped).</param>
public sealed class CreatePayableBatchCommandValidator(IRepository<Contact> contacts)
    : PayableBatchCriteriaValidator<CreatePayableBatchCommand>(c => c.Criteria, contacts, creating: true);
