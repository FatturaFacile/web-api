// <copyright file="QrBillSlipLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// The wording the SIX standard prescribes for the payment slip in each language.
/// </summary>
/// <param name="Receipt">Title of the receipt.</param>
/// <param name="Payment">Title of the payment part.</param>
/// <param name="Account">Heading of the account.</param>
/// <param name="Reference">Heading of the reference.</param>
/// <param name="Information">Heading of the additional information.</param>
/// <param name="PayableBy">Heading of the debtor.</param>
/// <param name="PayableByBlank">Heading of the empty debtor box.</param>
/// <param name="Currency">Heading of the currency.</param>
/// <param name="Amount">Heading of the amount.</param>
/// <param name="Acceptance">The acceptance point.</param>
public sealed record QrBillSlipLabels(
    string Receipt,
    string Payment,
    string Account,
    string Reference,
    string Information,
    string PayableBy,
    string PayableByBlank,
    string Currency,
    string Amount,
    string Acceptance)
{
    private static readonly QrBillSlipLabels English = new("Receipt", "Payment part", "Account / Payable to", "Reference", "Additional information", "Payable by", "Payable by (name/address)", "Currency", "Amount", "Acceptance point");

    private static readonly Dictionary<string, QrBillSlipLabels> ByLanguage = new(StringComparer.Ordinal)
    {
        ["en"] = English,
        ["it"] = new("Ricevuta", "Sezione pagamento", "Conto / Pagabile a", "Riferimento", "Informazioni aggiuntive", "Pagabile da", "Pagabile da (nome/indirizzo)", "Valuta", "Importo", "Punto di accettazione"),
        ["de"] = new("Empfangsschein", "Zahlteil", "Konto / Zahlbar an", "Referenz", "Zusätzliche Informationen", "Zahlbar durch", "Zahlbar durch (Name/Adresse)", "Währung", "Betrag", "Annahmestelle"),
        ["fr"] = new("Récépissé", "Section paiement", "Compte / Payable à", "Référence", "Informations supplémentaires", "Payable par", "Payable par (nom/adresse)", "Monnaie", "Montant", "Point de dépôt"),
    };

    /// <summary>
    /// Gets the wording of a language, English when it is not one of the four.
    /// </summary>
    /// <param name="language">The language.</param>
    /// <returns>The wording.</returns>
    public static QrBillSlipLabels For(string? language) =>
        language is not null && ByLanguage.TryGetValue(language, out var labels) ? labels : English;
}
