// <copyright file="GetBadDebtProvisionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Calculates the bad debt provision on the open receivables (Laravel "BadDebtProvisionService::calculate").
/// </summary>
/// <param name="CustomerId">Restricts the calculation to a customer.</param>
/// <param name="Currency">The currency; the default currency of the tenant when empty.</param>
public sealed record GetBadDebtProvisionQuery(Guid? CustomerId = null, string? Currency = null) : IQuery<ProvisionDto>;
