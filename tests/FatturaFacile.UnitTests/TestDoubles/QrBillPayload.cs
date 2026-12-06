// <copyright file="QrBillPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Builds the text payload of Swiss QR-bills (SPC 0200) for the parser and scan tests.
/// </summary>
public static class QrBillPayload
{
    public const string QrIban = "CH4431999123000889012";

    public const string Iban = "CH9300762011623852957";

    public const string QrReference = "210000000003139471430009017";

    public const string CreditorReference = "RF18539007547034";

#pragma warning disable S107
    public static string Build(
        string iban = QrIban,
        string referenceType = "QRR",
        string reference = QrReference,
        string amount = "1949.75",
        string currency = "CHF",
        string name = "Robert Schneider AG",
        string country = "CH",
        string message = "Invoice 4711",
        string version = "0200",
        string coding = "1",
        string trailer = "EPD",
        string newline = "\n")
    {
        var lines = new string[31];
        Array.Fill(lines, string.Empty);
        lines[0] = "SPC";
        lines[1] = version;
        lines[2] = coding;
        lines[3] = iban;
        lines[4] = "S";
        lines[5] = name;
        lines[6] = "Rue du Lac";
        lines[7] = "1268";
        lines[8] = "2501";
        lines[9] = "Biel";
        lines[10] = country;
        lines[18] = amount;
        lines[19] = currency;
        lines[27] = referenceType;
        lines[28] = reference;
        lines[29] = message;
        lines[30] = trailer;
        return string.Join(newline, lines);
    }

#pragma warning restore S107

    public static string WithLines(IReadOnlyList<string> lines) => string.Join('\n', lines);
}
