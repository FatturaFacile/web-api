// <copyright file="GetCustomerStatementQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Validates the filters of the statement.
/// </summary>
/// <param name="contacts">The contact repository (tenant scoped).</param>
public sealed class GetCustomerStatementQueryValidator(IRepository<Contact> contacts) : ReceivablesFilterValidator<GetCustomerStatementQuery>(q => q.Filter, contacts);
