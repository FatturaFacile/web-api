// <copyright file="ListEligibleInstallmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lookups;

/// <summary>Lists the open installments an effect can cover.</summary>
/// <param name="CustomerId">The customer to keep.</param>
/// <param name="Currency">The currency to keep.</param>
/// <param name="DueFrom">The first due date (yyyy-MM-dd).</param>
/// <param name="DueTo">The last due date (yyyy-MM-dd).</param>
public sealed record ListEligibleInstallmentsQuery(string? CustomerId, string? Currency, string? DueFrom, string? DueTo) : IQuery<IReadOnlyList<EligibleInstallmentDto>>;
