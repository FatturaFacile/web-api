// <copyright file="ListPaymentRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lists the payment runs ("GET .../payment-runs").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters of the query string.</param>
public sealed record ListPaymentRunsQuery(GridRequest Grid, PaymentRunsFilter Filter) : IQuery<GridResult<PaymentRunDto>>;
