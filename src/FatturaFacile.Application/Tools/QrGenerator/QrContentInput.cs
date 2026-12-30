// <copyright file="QrContentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.QrGenerator;

/// <summary>What was entered for a QR code; only the fields of the chosen kind are read.</summary>
public sealed class QrContentInput
{
    /// <summary>Gets the kind, see <see cref="QrContentKinds"/>.</summary>
    public string? Kind { get; init; }

    /// <summary>Gets the web address.</summary>
    public string? WebAddress { get; init; }

    /// <summary>Gets the free text, or the text of a message.</summary>
    public string? Text { get; init; }

    /// <summary>Gets the name of the wireless network.</summary>
    public string? Ssid { get; init; }

    /// <summary>Gets the protection of the network: "WPA", "WEP" or "nopass".</summary>
    public string? Security { get; init; }

    /// <summary>Gets the password of the network.</summary>
    public string? Password { get; init; }

    /// <summary>Gets a value indicating whether the network does not announce its name.</summary>
    public bool Hidden { get; init; }

    /// <summary>Gets the e-mail address to write to.</summary>
    public string? Recipient { get; init; }

    /// <summary>Gets the subject of the e-mail.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets the telephone number.</summary>
    public string? Phone { get; init; }

    /// <summary>Gets the name of the beneficiary of the transfer.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the IBAN of the beneficiary.</summary>
    public string? Iban { get; init; }

    /// <summary>Gets the BIC of the bank of the beneficiary.</summary>
    public string? Bic { get; init; }

    /// <summary>Gets the amount in euro; none leaves it to the payer.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the message of the transfer.</summary>
    public string? Remittance { get; init; }
}
