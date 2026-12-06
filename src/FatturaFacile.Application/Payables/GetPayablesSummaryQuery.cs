// <copyright file="GetPayablesSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Gets the totals of the supplier ledger in one currency.
/// </summary>
/// <param name="Filter">The raw query string (only the currency is used).</param>
public sealed record GetPayablesSummaryQuery(PayablesAgingFilter Filter) : IQuery<PayablesSummaryDto>;
