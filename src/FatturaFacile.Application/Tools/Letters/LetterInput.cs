// <copyright file="LetterInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools.PaymentSlip;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>What was entered for a letter.</summary>
public sealed class LetterInput
{
    /// <summary>Gets the company or person that writes.</summary>
    public PaymentSlipPartyInput? Sender { get; init; }

    /// <summary>Gets the e-mail address of the sender.</summary>
    public string? SenderEmail { get; init; }

    /// <summary>Gets the phone number of the sender.</summary>
    public string? SenderPhone { get; init; }

    /// <summary>Gets the logo as a "data:image/jpeg;base64," address.</summary>
    public string? Logo { get; init; }

    /// <summary>Gets the recipient.</summary>
    public PaymentSlipPartyInput? Recipient { get; init; }

    /// <summary>Gets the side of the address window, "left" or "right".</summary>
    public string? Window { get; init; }

    /// <summary>Gets the place the letter is written in.</summary>
    public string? Place { get; init; }

    /// <summary>Gets the date of the letter.</summary>
    public DateOnly? Date { get; init; }

    /// <summary>Gets the subject.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets the salutation.</summary>
    public string? Salutation { get; init; }

    /// <summary>Gets the text; an empty line starts a new paragraph.</summary>
    public string? Body { get; init; }

    /// <summary>Gets the closing formula.</summary>
    public string? Closing { get; init; }

    /// <summary>Gets the name under the signature.</summary>
    public string? Signature { get; init; }

    /// <summary>Gets the language of the letter: "it", "de", "fr" or "en".</summary>
    public string? Language { get; init; }
}
