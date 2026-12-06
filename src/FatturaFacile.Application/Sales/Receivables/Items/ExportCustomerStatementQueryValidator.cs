// <copyright file="ExportCustomerStatementQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Validates the filters of the statement.
/// </summary>
/// <param name="contacts">The contact repository (tenant scoped).</param>
public sealed class ExportCustomerStatementQueryValidator(IRepository<Contact> contacts) : ReceivablesFilterValidator<ExportCustomerStatementQuery>(q => q.Filter, contacts);
