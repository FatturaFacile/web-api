// <copyright file="ProvisionJournalRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// The adjusting entry a provision posting asks the ledger to book (Laravel "BadDebtProvisionPostingService").
/// </summary>
/// <param name="PostingId">The provision posting the entry belongs to.</param>
/// <param name="AsOf">The posting date of the entry.</param>
/// <param name="Currency">The currency of the amounts.</param>
/// <param name="AdjustmentAmount">The change of the provision: positive raises it (expense against provision), negative releases it.</param>
public sealed record ProvisionJournalRequest(Guid PostingId, DateOnly AsOf, string Currency, decimal AdjustmentAmount);
