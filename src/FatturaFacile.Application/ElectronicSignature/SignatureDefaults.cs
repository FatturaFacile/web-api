// <copyright file="SignatureDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The limits and defaults of the electronic signature module (Laravel "config/electronic_signature.php").</summary>
public static class SignatureDefaults
{
    /// <summary>The days a signing link lives when the request does not say.</summary>
    public const int DefaultExpirationDays = 14;

    /// <summary>The most days a signing link may live.</summary>
    public const int MaxExpirationDays = 90;

    /// <summary>The most recipients of an envelope.</summary>
    public const int MaxRecipients = 20;

    /// <summary>The most bytes of a document.</summary>
    public const int MaxDocumentBytes = 15 * 1024 * 1024;

    /// <summary>The digits of a one-time code.</summary>
    public const int OtpDigits = 6;

    /// <summary>The minutes a one-time code is good.</summary>
    public const int OtpTtlMinutes = 10;

    /// <summary>The wrong codes accepted before the code is locked.</summary>
    public const int OtpMaxAttempts = 5;

    /// <summary>The most characters of a drawn or typed signature.</summary>
    public const int MaxSignatureDataLength = 400_000;

    /// <summary>The prefix of a drawn signature.</summary>
    public const string PngDataUriPrefix = "data:image/png;base64,";

    /// <summary>Gets the days before the expiry on which a reminder is sent when the request does not say.</summary>
    public static IReadOnlyList<int> DefaultReminderDays { get; } = [3, 1];
}
