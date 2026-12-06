// <copyright file="StatementParty.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// The two parties of a statement.
/// </summary>
/// <param name="Tenant">The issuing tenant.</param>
/// <param name="Customer">The customer.</param>
public sealed record StatementParty(StatementTenantDto Tenant, StatementCustomerDto Customer);
