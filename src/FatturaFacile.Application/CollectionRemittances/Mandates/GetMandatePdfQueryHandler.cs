// <copyright file="GetMandatePdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.CollectionRemittances;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Handles <see cref="GetMandatePdfQuery"/>.</summary>
/// <param name="store">The mandate reader.</param>
/// <param name="company">The company.</param>
/// <param name="translator">The translator.</param>
public sealed class GetMandatePdfQueryHandler(MandateStore store, CollectionCompany company, ITranslator translator)
    : IRequestHandler<GetMandatePdfQuery, ScanFile>
{
    private const int LineWidth = 90;

    /// <inheritdoc/>
    public Task<ScanFile> Handle(GetMandatePdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IEnumerable<string> Wrap(string text)
    {
        var line = string.Empty;
        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.Length > 0 && line.Length + word.Length + 1 > LineWidth)
            {
                yield return line;
                line = word;
            }
            else
            {
                line = line.Length == 0 ? word : line + " " + word;
            }
        }

        yield return line;
    }

    private async Task<ScanFile> HandleCoreAsync(GetMandatePdfQuery request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var (_, creditor) = await company.ReadAsync(cancellationToken).ConfigureAwait(false);
        async Task<string> T(string key) =>
            await translator.TranslateAsync("collection_remittances." + key, cancellationToken: cancellationToken).ConfigureAwait(false) ?? key;

        var sepa = MandateSchemes.IsSepa(mandate.SchemeType);
        (string Key, string? Value)[] rows =
        [
            ("umr", mandate.UniqueMandateReference),
            ("scheme", await T("schemes." + mandate.SchemeType).ConfigureAwait(false)),
            ("creditor", creditor),
            ("creditor_id", mandate.CreditorIdentifier),
            ("debtor", mandate.DebtorName),
            ("debtor_address", mandate.DebtorAddress),
            ("iban", mandate.DebtorIban),
            ("bic", mandate.DebtorBic),
            ("sequence", mandate.SequenceType),
        ];
        List<string> lines = [];
        foreach (var (key, value) in rows)
        {
            lines.Add(await T("mandate_pdf." + key).ConfigureAwait(false) + ": " + value);
        }

        var sepaClause = string.Equals(mandate.SchemeType, MandateSchemes.SepaB2B, StringComparison.Ordinal) ? "authorization_b2b" : "authorization_core";
        lines.Add(string.Empty);
        lines.AddRange(Wrap(await T("mandate_pdf." + (sepa ? sepaClause : "authorization_swiss")).ConfigureAwait(false)));
        lines.Add(string.Empty);
        lines.Add(string.Empty);
        lines.Add(await T("mandate_pdf.place_date").ConfigureAwait(false) + ": ____________________");
        lines.Add(string.Empty);
        lines.Add(await T("mandate_pdf.signature").ConfigureAwait(false) + ": ____________________");
        var title = await T("mandate_pdf." + (sepa ? "title_sepa" : "title_swiss")).ConfigureAwait(false);
        return new ScanFile($"mandate-{mandate.Id}.pdf", "application/pdf", SimplePdfWriter.Write(title, lines));
    }
}
