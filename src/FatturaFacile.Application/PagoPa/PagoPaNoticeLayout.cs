// <copyright file="PagoPaNoticeLayout.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.PagoPaEbillHub;

namespace FatturaFacile.Application.PagoPa;

/// <summary>The text of a payment notice (avviso di pagamento pagoPA). The debtors are Italian citizens, so the notice is in Italian.</summary>
public static class PagoPaNoticeLayout
{
    /// <summary>The title of the notice.</summary>
    public const string Title = "Avviso di pagamento pagoPA";

    private const decimal CentsPerEuro = 100m;
    private const int GroupSize = 4;
    private const string DateFormat = "dd/MM/yyyy";

    /// <summary>Builds the lines of the notice.</summary>
    /// <param name="config">The configuration of the creditor.</param>
    /// <param name="position">The debt position.</param>
    /// <param name="plan">The installments of the position, in order.</param>
    /// <returns>The lines under the title.</returns>
    public static IReadOnlyList<string> Lines(PagoPaIntermediaryConfig config, PagoPaDebtPosition position, IReadOnlyList<PagoPaInstallment> plan)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(plan);
        List<string> lines =
        [
            "Ente creditore: " + config.CreditorName,
            "Codice fiscale ente creditore: " + config.CreditorFiscalCode,
        ];
        if (!string.IsNullOrWhiteSpace(config.CbillCode))
        {
            lines.Add("Codice CBILL: " + config.CbillCode);
        }

        lines.Add(string.Empty);
        lines.Add("Intestatario: " + position.DebtorFullName);
        if (!string.IsNullOrWhiteSpace(position.DebtorFiscalCode))
        {
            lines.Add("Codice fiscale intestatario: " + position.DebtorFiscalCode);
        }

        lines.Add("Causale: " + (position.Causale ?? "-"));
        lines.Add(string.Empty);
        if (plan.Count == 0)
        {
            lines.AddRange(Payment("Importo", position.NoticeNumber, position.Iuv, position.AmountCents, position.DueDate));
        }
        else
        {
            foreach (var installment in plan)
            {
                lines.AddRange(Payment(string.Create(CultureInfo.InvariantCulture, $"Rata {installment.InstallmentNumber}"), installment.NoticeNumber, installment.Iuv, installment.AmountCents, installment.DueDate));
            }
        }

        lines.Add("QR code: " + PagoPaNotices.QrPayload(position.NoticeNumber, config.CreditorFiscalCode, position.AmountCents));
        lines.Add("Puoi pagare questo avviso con l'app IO, la tua banca o presso i canali abilitati a pagoPA.");
        return lines;
    }

    /// <summary>Formats a number of a notice in groups of four digits.</summary>
    /// <param name="noticeNumber">The number of the notice.</param>
    /// <returns>The groups, separated by a space.</returns>
    public static string Grouped(string noticeNumber)
    {
        ArgumentNullException.ThrowIfNull(noticeNumber);
        return string.Join(' ', noticeNumber.Chunk(GroupSize).Select(group => new string(group)));
    }

    private static List<string> Payment(string label, string noticeNumber, string iuv, long amountCents, DateOnly dueDate)
    {
        var euros = (amountCents / CentsPerEuro).ToString("0.00", CultureInfo.InvariantCulture);
        return
        [
            string.Create(CultureInfo.InvariantCulture, $"{label}: EUR {euros} entro il {dueDate.ToString(DateFormat, CultureInfo.InvariantCulture)}"),
            "Codice avviso: " + Grouped(noticeNumber),
            "IUV: " + iuv,
            string.Empty,
        ];
    }
}
