// <copyright file="PlannedCommissionLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// The commission planned for one invoice line, before the entries are created.
/// </summary>
/// <param name="Item">The invoice line.</param>
/// <param name="Rule">The winning rule, or <see langword="null"/> when the fallback rate applies.</param>
/// <param name="Base">The net amount of the line, rounded to cents.</param>
/// <param name="Rate">The rate applied: four decimals, the effective rate of a tiered rule, or <see langword="null"/> for a fixed rule.</param>
/// <param name="Commission">The commission of the line, rounded to cents.</param>
public sealed record PlannedCommissionLine(InvoiceItem Item, CommissionRule? Rule, decimal Base, decimal? Rate, decimal Commission);
