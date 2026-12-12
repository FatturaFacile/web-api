// <copyright file="ListPaymentProposalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Lists the payment proposals, the latest first ("GET /api/v1/treasury/payment-proposals").
/// </summary>
/// <param name="Grid">The grid request: paging, sorting and the "grid_values" mode.</param>
/// <param name="Status">The status to keep (draft, converted or rejected), as sent.</param>
public sealed record ListPaymentProposalsQuery(GridRequest Grid, string? Status) : IQuery<GridResult<PaymentProposalDto>>;
