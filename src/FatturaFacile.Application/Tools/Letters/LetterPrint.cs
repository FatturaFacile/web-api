// <copyright file="LetterPrint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Strategies.Swiss;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>The content of a letter, rewritten with the characters that can be printed.</summary>
/// <param name="Sender">The sender.</param>
/// <param name="Contact">The e-mail address and phone number of the sender.</param>
/// <param name="Recipient">The recipient.</param>
/// <param name="Place">The place.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Salutation">The salutation.</param>
/// <param name="Body">The lines of the text; empty ones separate paragraphs.</param>
/// <param name="Closing">The closing formula.</param>
/// <param name="Signature">The name under the signature.</param>
public sealed record LetterPrint(
    SwissQrBillAddress Sender,
    string Contact,
    SwissQrBillAddress Recipient,
    string Place,
    string Subject,
    string Salutation,
    IReadOnlyList<string> Body,
    string Closing,
    string Signature);
