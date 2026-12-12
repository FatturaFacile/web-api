// <copyright file="PaymentProposalGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// The columns of the payment proposals a grid may filter, sort and list.
/// </summary>
public static class PaymentProposalGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<PaymentProposal> Map { get; } = new GridColumnMap<PaymentProposal>()
        .Add("id", p => p.Id)
        .Add("proposal_number", p => p.ProposalNumber)
        .Add("status", p => p.Status)
        .Add("bank_account_id", p => p.BankAccountId)
        .Add("format", p => p.Format)
        .Add("execution_date", p => p.ExecutionDate)
        .Add("due_until", p => p.DueUntil)
        .Add("currency", p => p.Currency)
        .Add("total_amount", p => p.TotalAmount)
        .Add("total_discount", p => p.TotalDiscount)
        .Add("item_count", p => p.ItemCount)
        .Add("created_at", p => p.CreatedAt);
}
