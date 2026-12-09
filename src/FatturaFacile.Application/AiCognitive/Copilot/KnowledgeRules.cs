// <copyright file="KnowledgeRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// The Swiss and Italian fiscal rules every company index holds (Laravel "VectorIndexService::fiscalRules"). They are a short orientation
/// for the copilot, not legal advice.
/// </summary>
public static class KnowledgeRules
{
    /// <summary>The type of source of a fiscal rule.</summary>
    public const string SourceType = "fiscal_rule";

    /// <summary>Gets the rules, by key.</summary>
    public static IReadOnlyDictionary<string, string> All { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["ch_vat_rates"] = "Switzerland MWST: standard rate 8.1%, reduced rate 2.6% for food and books, special rate 3.8% for accommodation. Exports are exempt.",
        ["ch_qr_bill"] = "Swiss QR-bill: the payment slip needs the creditor IBAN or QR-IBAN, the creditor and debtor name and address, the amount and currency (CHF or EUR) and a QR reference or SCOR reference.",
        ["it_vat_rates"] = "Italy IVA: ordinary rate 22%, reduced rates 10%, 5% and 4%. Reverse charge (inversione contabile) applies to defined domestic supplies; the invoice shows the nature code N6.x.",
        ["it_sdi"] = "Italy SDI: the electronic invoice (FatturaPA XML) is sent through the Sistema di Interscambio; the customer is reached by SDI code or PEC; the document needs customer VAT number or Codice Fiscale.",
        ["ch_retention"] = "Switzerland GeBüV and Art. 958f CO: business records are kept for ten years in a form that cannot be altered.",
        ["it_retention"] = "Italy: accounting records and invoices are kept for ten years (art. 2220 Codice Civile) and may be preserved digitally under the conservazione sostitutiva rules.",
    };
}
