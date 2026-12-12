// <copyright file="PagoPaNoticeGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// The columns the pagoPA notice grid can sort, filter and list the values of.
/// </summary>
public static class PagoPaNoticeGridColumns
{
    /// <summary>Gets the columns of the notices.</summary>
    public static GridColumnMap<PagoPaPaymentNotice> Notices { get; } = new GridColumnMap<PagoPaPaymentNotice>()
        .Add("id", n => n.Id)
        .Add("invoice_id", n => n.InvoiceId)
        .Add("debtor_name", n => n.DebtorName)
        .Add("debtor_fiscal_code", n => n.DebtorFiscalCode)
        .Add("amount", n => n.Amount)
        .Add("currency", n => n.Currency)
        .Add("due_date", n => n.DueDate)
        .Add("causale", n => n.Causale)
        .Add("iuv", n => n.Iuv)
        .Add("notice_code", n => n.NoticeCode)
        .Add("status", n => n.Status)
        .Add("paid_at", n => n.PaidAt)
        .Add("created_at", n => n.CreatedAt);
}
