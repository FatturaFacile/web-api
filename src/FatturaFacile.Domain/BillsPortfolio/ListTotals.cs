// <copyright file="ListTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The totals of a presentation list.
/// </summary>
/// <param name="Nominal">The nominal amount.</param>
/// <param name="Exposure">The amount drawn on the castelletto.</param>
/// <param name="Interest">The discount interest.</param>
/// <param name="Commission">The commissions.</param>
/// <param name="Net">The net proceeds.</param>
/// <param name="AverageBankDays">The bank days weighted by the nominal.</param>
public sealed record ListTotals(decimal Nominal, decimal Exposure, decimal Interest, decimal Commission, decimal Net, decimal AverageBankDays);
