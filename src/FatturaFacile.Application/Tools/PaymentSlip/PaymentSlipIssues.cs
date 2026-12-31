// <copyright file="PaymentSlipIssues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.PaymentSlip;

/// <summary>Why a payment slip cannot be built yet; the client translates the codes.</summary>
public static class PaymentSlipIssues
{
    /// <summary>The creditor lacks a name, postal code or town.</summary>
    public const string CreditorIncomplete = "creditor_incomplete";

    /// <summary>No IBAN was entered.</summary>
    public const string IbanMissing = "iban_missing";

    /// <summary>The IBAN is not valid.</summary>
    public const string IbanInvalid = "iban_invalid";

    /// <summary>The IBAN is neither Swiss nor of Liechtenstein.</summary>
    public const string IbanCountry = "iban_country";

    /// <summary>The amount is outside 0.01 to 999999999.99 or has more than two decimals.</summary>
    public const string AmountInvalid = "amount_invalid";

    /// <summary>The payer was started but lacks a name, postal code or town.</summary>
    public const string DebtorIncomplete = "debtor_incomplete";

    /// <summary>A country is not a two-letter code.</summary>
    public const string CountryInvalid = "country_invalid";

    /// <summary>A text holds characters a slip cannot print.</summary>
    public const string CharactersUnsupported = "characters_unsupported";

    /// <summary>A text is longer than the slip allows.</summary>
    public const string TextTooLong = "text_too_long";

    /// <summary>A QR-IBAN needs a reference.</summary>
    public const string ReferenceMissing = "reference_missing";

    /// <summary>A QR reference is made of digits only.</summary>
    public const string ReferenceDigitsOnly = "reference_digits_only";

    /// <summary>The reference has a wrong check digit or format.</summary>
    public const string ReferenceInvalid = "reference_invalid";

    /// <summary>A QR reference was entered for an ordinary IBAN.</summary>
    public const string ReferenceNeedsQrIban = "reference_needs_qr_iban";

    /// <summary>The reference is too long for the account.</summary>
    public const string ReferenceTooLong = "reference_too_long";
}
