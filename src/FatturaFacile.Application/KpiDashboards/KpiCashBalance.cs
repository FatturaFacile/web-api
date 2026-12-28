// <copyright file="KpiCashBalance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The balance of a bank account at a day.</summary>
/// <param name="BankAccountId">The bank account id.</param>
/// <param name="Date">The date.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Balance">The balance.</param>
public sealed record KpiCashBalance(Guid BankAccountId, DateOnly Date, string Currency, decimal Balance);
