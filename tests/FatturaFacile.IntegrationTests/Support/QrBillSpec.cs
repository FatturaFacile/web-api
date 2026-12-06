// <copyright file="QrBillSpec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The attributes of a generated Swiss QR-bill payload.
/// </summary>
public sealed record QrBillSpec
{
    public string Iban { get; init; } = QrBillTestPayload.QrIban;

    public string ReferenceType { get; init; } = "QRR";

    public string Reference { get; init; } = QrBillTestPayload.QrReference;

    public string Amount { get; init; } = "1949.75";

    public string Currency { get; init; } = "CHF";

    public string Creditor { get; init; } = "Robert Schneider AG";

    public string Country { get; init; } = "CH";

    public string Message { get; init; } = "Invoice 10 2026";

    public string Version { get; init; } = "0200";

    public string Trailer { get; init; } = "EPD";
}
