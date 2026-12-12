// <copyright file="PagoPaNoticePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Turns a pagoPA notice into its representation.
/// </summary>
public static class PagoPaNoticePresenter
{
    /// <summary>Presents a notice.</summary>
    /// <param name="notice">The notice.</param>
    /// <returns>The notice, as the API shows it.</returns>
    public static PagoPaNoticeDto Present(PagoPaPaymentNotice notice)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return new PagoPaNoticeDto(
            notice.Id,
            notice.InvoiceId,
            notice.ReferenceType,
            notice.ReferenceId,
            notice.DebtorName,
            notice.DebtorFiscalCode,
            notice.Amount,
            notice.Currency,
            notice.DueDate,
            notice.Causale,
            notice.Iuv,
            notice.NoticeCode,
            notice.CreditorFiscalCode,
            notice.Status,
            notice.PaidAt);
    }
}
