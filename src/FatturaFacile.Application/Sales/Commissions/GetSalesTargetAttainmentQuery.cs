// <copyright file="GetSalesTargetAttainmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Compares the targets touching a period with the net sales of the issued invoices ("GET
/// /api/v1/invoicing/sales-targets/attainment"): every target for a manager, the own and the own team ones for the other
/// members.
/// </summary>
/// <param name="From">The first day of the period, as sent (a "Y-m-d" date).</param>
/// <param name="To">The last day of the period, as sent (a "Y-m-d" date not before the first one).</param>
public sealed record GetSalesTargetAttainmentQuery(string? From, string? To) : IQuery<IReadOnlyList<SalesTargetAttainmentDto>>;
