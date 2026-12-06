// <copyright file="CommissionAccrualDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// The outcome of an accrual run.
/// </summary>
/// <param name="Accrued">The number of commissions created.</param>
/// <param name="SkippedForeignCurrency">The number of invoices left out because they are not in the accounting currency.</param>
public sealed record CommissionAccrualDto(int Accrued, int SkippedForeignCurrency);
