// <copyright file="ListPaymentBatchesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Lists the payment batches of the tenant, the latest execution date first, optionally by status and bank account.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status to keep, as it was sent.</param>
/// <param name="BankAccountId">The bank account to keep, as it was sent.</param>
public sealed record ListPaymentBatchesQuery(GridRequest Grid, string? Status, string? BankAccountId) : IQuery<GridResult<PaymentBatchDto>>;
