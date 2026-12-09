// <copyright file="CustomsOriginRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.CrossBorder;

/// <summary>
/// Decides whether an invoice qualifies for preferential duty and writes the origin declaration (Laravel
/// "EvaluateCustomsOriginAction" and "GenerateInvoiceOriginDeclarationAction").
/// </summary>
public static class CustomsOriginRules
{
    private const string Rex = "rex";
    private const string ApprovedExporter = "approved_exporter";
    private const string FallbackLocale = "en";
    private const string Union = "EU";
    private const string Franc = "CHF";
    private const string Euro = "EUR";

    private static readonly string[] Locales = ["it", "de", "fr", FallbackLocale];

    private static readonly Dictionary<string, string[]> OriginNames = new(StringComparer.Ordinal)
    {
        ["CH"] = ["Svizzera", "Schweiz", "Suisse", "Switzerland"],
        ["LI"] = ["Liechtenstein", "Liechtenstein", "Liechtenstein", "Liechtenstein"],
        ["GB"] = ["Regno Unito", "Vereinigtes K\u00F6nigreich", "Royaume-Uni", "United Kingdom"],
        ["NO"] = ["Norvegia", "Norwegen", "Norv\u00E8ge", "Norway"],
        ["IS"] = ["Islanda", "Island", "Islande", "Iceland"],
        [Union] = ["Unione Europea", "Europ\u00E4ische Union", "Union europ\u00E9enne", "European Union"],
    };

    /// <summary>
    /// The language of the declaration: one of it, de, fr and en.
    /// </summary>
    /// <param name="locale">The requested or current culture name.</param>
    /// <returns>The two-letter language, English when unknown.</returns>
    public static string Language(string? locale)
    {
        var language = locale is { Length: >= 2 } ? locale[..2].ToLowerInvariant() : FallbackLocale;
        return Locales.Contains(language, StringComparer.Ordinal) ? language : FallbackLocale;
    }

    /// <summary>
    /// Evaluates the invoice. The preferred agreement is the one already on the invoice, then the first by code.
    /// </summary>
    /// <param name="input">The data of the evaluation.</param>
    /// <returns>The outcome.</returns>
    public static CustomsOriginEvaluation Evaluate(CustomsOriginInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var exporter = input.Tenant.Country.ToUpperInvariant();
        var importer = (input.ImporterCountry ?? string.Empty).ToUpperInvariant();
        List<InvoiceItem> preferential = [.. input.Items.Where(i => string.Equals(i.OriginType, InvoiceItem.OriginPreferential, StringComparison.Ordinal))];
        var value = Math.Round(preferential.Sum(i => i.LineTotal), 2, MidpointRounding.AwayFromZero);
        var agreement = Agreement(input.Agreements, input.Invoice.FreeTradeAgreementId, exporter, importer);

        var currency = input.Invoice.Currency;
        var comparable = value;
        if (currency is not (Euro or Franc))
        {
            currency = input.Tenant.DefaultCurrency;
            comparable = Math.Round(value * input.Invoice.ExchangeRate, 2, MidpointRounding.AwayFromZero);
        }

        var threshold = string.Equals(currency, Franc, StringComparison.Ordinal) ? agreement?.ValueThresholdChf : agreement?.ValueThresholdEur;
        var above = comparable > threshold;
        var (number, type) = Authorization(input.Tenant, agreement, input.AuthorizationOverride);
        var eligible = agreement is not null && preferential.Count > 0;
        return new CustomsOriginEvaluation(
            exporter,
            importer,
            agreement,
            value,
            threshold,
            currency,
            above,
            number,
            type,
            eligible && (!above || number is not null),
            eligible);
    }

    /// <summary>
    /// Writes the declaration from the template of the agreement.
    /// </summary>
    /// <param name="evaluation">The outcome of the evaluation.</param>
    /// <param name="language">The language of the declaration.</param>
    /// <returns>The text, or <see langword="null"/> when no declaration may be written.</returns>
    public static string? Declaration(CustomsOriginEvaluation evaluation, string language)
    {
        ArgumentNullException.ThrowIfNull(evaluation);
        ArgumentNullException.ThrowIfNull(language);
        if (evaluation.Agreement is not { } agreement || !evaluation.DeclarationAllowed)
        {
            return null;
        }

        var templates = evaluation.AuthorizationNumber is null ? agreement.DeclarationTemplatesNoAuth : agreement.DeclarationTemplates;
        if (!templates.TryGetValue(language, out var template) && !templates.TryGetValue(FallbackLocale, out template))
        {
            return null;
        }

        var names = OriginNames.GetValueOrDefault(evaluation.ExporterCountry) ?? OriginNames[Union];
        return template
            .Replace("{customs_auth_number}", evaluation.AuthorizationNumber ?? string.Empty, StringComparison.Ordinal)
            .Replace("{preferential_origin}", names[Math.Max(0, Array.IndexOf(Locales, language))], StringComparison.Ordinal);
    }

    private static FreeTradeAgreement? Agreement(IReadOnlyList<FreeTradeAgreement> agreements, Guid? preferred, string exporter, string importer)
    {
        if (exporter.Length == 0 || importer.Length == 0 || string.Equals(exporter, importer, StringComparison.Ordinal))
        {
            return null;
        }

        List<FreeTradeAgreement> covering =
        [
            .. agreements
                .Where(a => a.IsActive && a.PartnerCountries.Contains(exporter, StringComparer.Ordinal) && a.PartnerCountries.Contains(importer, StringComparer.Ordinal))
                .OrderBy(a => a.Code, StringComparer.Ordinal),
        ];
        return covering.Find(a => a.Id == preferred) ?? covering.FirstOrDefault();
    }

    private static (string? Number, string? Type) Authorization(Tenant tenant, FreeTradeAgreement? agreement, string? requested)
    {
        if (!string.IsNullOrWhiteSpace(requested))
        {
            return (requested.Trim(), agreement?.SupportsRex == true ? Rex : ApprovedExporter);
        }

        if (agreement?.SupportsRex == true && !string.IsNullOrWhiteSpace(tenant.RexExporterNumber))
        {
            return (tenant.RexExporterNumber.Trim(), Rex);
        }

        return agreement?.SupportsApprovedExporter == true && !string.IsNullOrWhiteSpace(tenant.CustomsApprovedExporterNumber)
            ? (tenant.CustomsApprovedExporterNumber.Trim(), ApprovedExporter)
            : (null, null);
    }
}
