// <copyright file="QrBillTestPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Builds Swiss QR-bill text payloads (SPC 0200) for the scan tests.
/// </summary>
public static class QrBillTestPayload
{
    public const string QrIban = "CH4431999123000889012";

    public const string ClassicIban = "CH9300762011623852957";

    public const string QrReference = "210000000003139471430009017";

    public const string CreditorReference = "RF18539007547034";

    public static string Build(QrBillSpec? spec = null)
    {
        var value = spec ?? new QrBillSpec();
        var (iban, referenceType, reference, amount, currency) = (value.Iban, value.ReferenceType, value.Reference, value.Amount, value.Currency);
        var (creditor, country, message, version, trailer) = (value.Creditor, value.Country, value.Message, value.Version, value.Trailer);
        string[] lines =
        [
            "SPC",
            version,
            "1",
            iban,
            "S",
            creditor,
            "Rue du Lac",
            "1268",
            "2501",
            "Biel",
            country,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            amount,
            currency,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            referenceType,
            reference,
            message,
            trailer,
        ];
        return string.Join('\n', lines);
    }
}
