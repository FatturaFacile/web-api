// <copyright file="QrContentIssues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.QrGenerator;

/// <summary>Why the content of a QR code cannot be built yet; the client translates the codes.</summary>
public static class QrContentIssues
{
    /// <summary>Nothing was entered.</summary>
    public const string Empty = "empty";

    /// <summary>The web address contains spaces.</summary>
    public const string AddressInvalid = "address_invalid";

    /// <summary>The network has no name.</summary>
    public const string SsidMissing = "ssid_missing";

    /// <summary>A protected network has no password.</summary>
    public const string PasswordMissing = "password_missing";

    /// <summary>The e-mail address is not one.</summary>
    public const string EmailInvalid = "email_invalid";

    /// <summary>The telephone number has no digit.</summary>
    public const string PhoneInvalid = "phone_invalid";

    /// <summary>The beneficiary has no name.</summary>
    public const string NameMissing = "name_missing";

    /// <summary>The IBAN is not valid.</summary>
    public const string IbanInvalid = "iban_invalid";

    /// <summary>The BIC is not valid.</summary>
    public const string BicInvalid = "bic_invalid";

    /// <summary>The amount is outside what a transfer allows.</summary>
    public const string AmountInvalid = "amount_invalid";

    /// <summary>The content is longer than the standard allows.</summary>
    public const string TooLong = "too_long";
}
