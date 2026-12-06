// <copyright file="GetReceivableLedgerQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Validates the filters of the receivables ledger.
/// </summary>
/// <param name="contacts">The contact repository (tenant scoped).</param>
public sealed class GetReceivableLedgerQueryValidator(IRepository<Contact> contacts) : ReceivablesFilterValidator<GetReceivableLedgerQuery>(q => q.Filter, contacts);
