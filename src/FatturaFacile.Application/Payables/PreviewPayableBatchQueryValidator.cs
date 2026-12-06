// <copyright file="PreviewPayableBatchQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the criteria of a batch preview: the tick lists are optional.
/// </summary>
/// <param name="contacts">The suppliers (tenant scoped).</param>
public sealed class PreviewPayableBatchQueryValidator(IRepository<Contact> contacts)
    : PayableBatchCriteriaValidator<PreviewPayableBatchQuery>(q => q.Criteria, contacts, creating: false);
