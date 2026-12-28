// <copyright file="TaxF24PdfComposer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Lays out the Modello F24 as a PDF table, with the texts of the translation store ("TAXPAY.DOC.*").</summary>
/// <param name="translator">The translator.</param>
/// <param name="renderer">The PDF renderer.</param>
public sealed class TaxF24PdfComposer(ITranslator translator, ITabularPdfRenderer renderer)
{
    /// <summary>Renders a delegation.</summary>
    /// <param name="f24">The delegation.</param>
    /// <param name="rows">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    public Task<byte[]> RenderAsync(TaxF24Delegation f24, IReadOnlyList<TaxF24Line> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(f24);
        ArgumentNullException.ThrowIfNull(rows);
        return RenderCoreAsync(f24, rows, cancellationToken);
    }

    private static string Money(decimal amount) => amount == 0m ? string.Empty : amount.ToString("0.00", CultureInfo.InvariantCulture);

    private async Task<string> TextAsync(string key, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? key;

    private async Task<byte[]> RenderCoreAsync(TaxF24Delegation f24, IReadOnlyList<TaxF24Line> rows, CancellationToken cancellationToken)
    {
        Task<string> Doc(string key) => TextAsync("TAXPAY.DOC." + key, cancellationToken);
        List<IReadOnlyList<string>> body =
        [
            [await Doc("FISCAL_CODE").ConfigureAwait(false) + ": " + f24.TaxpayerFiscalCode],
            [await Doc("VAT_NUMBER").ConfigureAwait(false) + ": " + f24.VatNumber],
            [await Doc("NAME").ConfigureAwait(false) + ": " + f24.TaxpayerName],
            [await Doc("PAYMENT_DATE").ConfigureAwait(false) + ": " + f24.PaymentDueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)],
            [await Doc("CHANNEL").ConfigureAwait(false) + ": " + await TextAsync("TAXPAY.V.channel." + f24.TransmissionChannel, cancellationToken).ConfigureAwait(false)],
        ];
        var section = string.Empty;
        foreach (var line in TaxF24FlowBuilder.Ordered(rows))
        {
            if (!string.Equals(line.Section, section, StringComparison.Ordinal))
            {
                section = line.Section;
                body.Add([await Doc("SECTION." + section).ConfigureAwait(false)]);
            }

            body.Add([line.EntityCode ?? string.Empty, line.TaxCode, line.Installment ?? string.Empty, line.ReferenceNumber ?? string.Empty, line.ReferenceYear ?? string.Empty, Money(line.DebitAmount), Money(line.CreditAmount)]);
        }

        string[] headers =
        [
            await Doc("COL_ENTITY").ConfigureAwait(false),
            await Doc("COL_CODE").ConfigureAwait(false),
            await Doc("COL_INSTALLMENT").ConfigureAwait(false),
            await Doc("COL_REFERENCE").ConfigureAwait(false),
            await Doc("COL_YEAR").ConfigureAwait(false),
            await Doc("COL_DEBIT").ConfigureAwait(false),
            await Doc("COL_CREDIT").ConfigureAwait(false),
        ];
        string[] footer =
        [
            await Doc("TOTAL_DEBIT").ConfigureAwait(false) + ": " + f24.TotalDebit.ToString("0.00", CultureInfo.InvariantCulture),
            await Doc("TOTAL_CREDIT").ConfigureAwait(false) + ": " + f24.TotalCreditOffset.ToString("0.00", CultureInfo.InvariantCulture),
            await Doc("NET").ConfigureAwait(false) + ": " + f24.FinalNetBalance.ToString("0.00", CultureInfo.InvariantCulture),
        ];
        var title = await Doc("TITLE").ConfigureAwait(false) + " " + f24.Reference;
        return await renderer.RenderAsync(new TabularPdfDocument(title, await Doc("TAXPAYER").ConfigureAwait(false), headers, body, footer), 1, cancellationToken).ConfigureAwait(false);
    }
}
