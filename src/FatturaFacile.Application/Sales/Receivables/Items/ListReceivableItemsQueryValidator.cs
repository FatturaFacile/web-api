// <copyright file="ListReceivableItemsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Validates the filters of the receivable items listing.
/// </summary>
/// <param name="contacts">The contact repository (tenant scoped).</param>
public sealed class ListReceivableItemsQueryValidator(IRepository<Contact> contacts) : ReceivablesFilterValidator<ListReceivableItemsQuery>(q => q.Filter, contacts);
