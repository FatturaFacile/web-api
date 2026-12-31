// <copyright file="ParsedEnvelope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail.Mime;

/// <summary>
/// A certified message taken apart.
/// </summary>
/// <param name="Headers">Headers of the outer message, names in lower case.</param>
/// <param name="MessageId">Message-ID.</param>
/// <param name="Subject">Subject written by the sender.</param>
/// <param name="From">Sender address.</param>
/// <param name="To">Recipient addresses.</param>
/// <param name="Date">Date header, UTC.</param>
/// <param name="BodyText">Body text.</param>
/// <param name="ReceiptHeader">The X-Ricevuta header.</param>
/// <param name="ReferencedMessageId">The X-Riferimento-Message-ID header.</param>
/// <param name="Daticert">daticert.xml.</param>
/// <param name="Postacert">The original message of the sender.</param>
/// <param name="Signature">smime.p7s.</param>
/// <param name="InnerHeaders">Headers of the original message.</param>
/// <param name="Attachments">Attached files.</param>
/// <param name="IsSigned">Whether the message is signed.</param>
public sealed record ParsedEnvelope(
    IReadOnlyDictionary<string, string> Headers,
    string? MessageId,
    string? Subject,
    string? From,
    IReadOnlyList<string> To,
    DateTime? Date,
    string BodyText,
    string? ReceiptHeader,
    string? ReferencedMessageId,
    ReadOnlyMemory<byte>? Daticert,
    ReadOnlyMemory<byte>? Postacert,
    ReadOnlyMemory<byte>? Signature,
    IReadOnlyDictionary<string, string> InnerHeaders,
    IReadOnlyList<ParsedAttachment> Attachments,
    bool IsSigned);
