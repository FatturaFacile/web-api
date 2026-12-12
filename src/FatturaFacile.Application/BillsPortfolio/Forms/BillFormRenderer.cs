// <copyright file="BillFormRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.BillsPortfolio.Forms;

/// <summary>The printable form of a promissory note, an accepted draft or a payable bill, in the language asked for.</summary>
/// <param name="translator">The translator.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="stamps">The stamp rules, for the country of the company.</param>
public sealed class BillFormRenderer(
    ITranslator translator,
    IRepository<Contact> contacts,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    StampRuleResolver stamps)
{
    /// <summary>Renders the form.</summary>
    /// <param name="effect">The effect.</param>
    /// <param name="language">The language: it (default), de, fr or en.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    public Task<byte[]> RenderAsync(PortfolioEffect effect, string? language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(effect);
        return RenderCoreAsync(effect, new[] { "de", "fr", "en" }.Contains(language, StringComparer.Ordinal) ? language! : "it", cancellationToken);
    }

    private static string Money(decimal value) => value.ToString("#,##0.00", CultureInfo.InvariantCulture).Replace(',', '\'');

    private static string Day(DateOnly date) => date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    private static string SwissCoordinates(string? iid) => iid is null ? string.Empty : "IID " + iid;

    private static LocaleCode LocaleOf(string language) => language switch
    {
        "de" => LocaleCode.GermanSwitzerland,
        "fr" => LocaleCode.FrenchSwitzerland,
        "en" => LocaleCode.English,
        _ => LocaleCode.ItalianSwitzerland,
    };

    private async Task<byte[]> RenderCoreAsync(PortfolioEffect effect, string language, CancellationToken cancellationToken)
    {
        var locale = LocaleOf(language);
        async Task<string> T(string key) =>
            await translator.TranslateAsync("bills_portfolio." + key, locale, cancellationToken: cancellationToken).ConfigureAwait(false) ?? key;

        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var passive = string.Equals(effect.EffectType, EffectTypes.PayableBill, StringComparison.Ordinal);
        var note = string.Equals(effect.EffectType, EffectTypes.PromissoryNote, StringComparison.Ordinal);
        var receivableVariant = note ? "pagaro" : "tratta";
        var variant = passive ? "passive" : receivableVariant;
        var partyId = passive ? effect.SupplierId : effect.CustomerId;
        var party = partyId is { } id ? await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var debtor = effect.DraweeName ?? party?.DisplayName ?? string.Empty;
        if (party?.VatNumber is { Length: > 0 } vat)
        {
            debtor += " - " + await T("bill_form.vat").ConfigureAwait(false) + " " + vat;
        }

        var coordinates = effect.Abi is not null || effect.Cab is not null
            ? "ABI " + effect.Abi + " / CAB " + effect.Cab
            : SwissCoordinates(effect.SwissIid);
        var place = effect.PaymentPlace is { Length: > 0 } where ? where + ", " : string.Empty;
        (string Key, string Value)[] rows =
        [
            ("protocol", effect.ProtocolNumber + " - " + effect.EffectNumber),
            ("place_date", place + Day(effect.IssueDate)),
            ("due_date", Day(effect.DueDate)),
            ("amount_figures", effect.Currency + " " + Money(effect.Amount)),
            ("amount_words", AmountInWords.Of(effect.Amount, language) + " " + effect.Currency),
            ("pay_to", effect.PayeeName ?? tenant?.LegalName ?? string.Empty),
            ("debtor", debtor),
            ("domicile", (effect.DomicileBankName + " " + coordinates).Trim()),
            ("iban_bic", (effect.Iban + " " + effect.Bic).Trim()),
            ("drawer", effect.DrawerName ?? tenant?.LegalName ?? string.Empty),
        ];

        List<string> lines = [];
        foreach (var (key, value) in rows)
        {
            lines.Add(await T("bill_form." + key).ConfigureAwait(false) + ": " + value);
        }

        lines.Add(string.Empty);
        lines.Add(await T("bill_form.clause_" + variant).ConfigureAwait(false));
        lines.Add(string.Empty);
        lines.Add(await T("bill_form.stamp_box").ConfigureAwait(false));
        lines.Add(await T("bill_form.stamp_rate").ConfigureAwait(false) + ": " + effect.StampRatePerMille.ToString("0.000", CultureInfo.InvariantCulture) + " per mille");
        lines.Add(await T("bill_form.stamp_expected").ConfigureAwait(false) + ": " + effect.Currency + " " + Money(effect.StampDutyExpected));
        lines.Add(await T("bill_form.stamp_declared").ConfigureAwait(false) + ": " + (effect.StampDutyDeclared is { } declared ? effect.Currency + " " + Money(declared) : "-"));
        lines.Add(await T("bill_form.stamp_status").ConfigureAwait(false) + ": " + await T("stamp_statuses." + effect.StampDutyStatus).ConfigureAwait(false));
        if (string.Equals(await stamps.CountryAsync(cancellationToken).ConfigureAwait(false), "CH", StringComparison.Ordinal))
        {
            lines.Add(string.Empty);
            lines.Add(await T("bill_form.legal_ch").ConfigureAwait(false));
        }

        var second = string.Equals(effect.EffectType, EffectTypes.AcceptedDraft, StringComparison.Ordinal) ? "signature_drawee" : "signature_debtor";
        lines.Add(string.Empty);
        lines.Add(await T("bill_form.signature_drawer").ConfigureAwait(false) + ": ____________________");
        lines.Add(string.Empty);
        lines.Add(await T("bill_form." + second).ConfigureAwait(false) + ": ____________________");
        return SimplePdfWriter.Write(await T("bill_form.title_" + variant).ConfigureAwait(false), lines);
    }
}
