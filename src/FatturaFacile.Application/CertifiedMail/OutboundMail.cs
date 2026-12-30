// <copyright file="OutboundMail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>A certified message ready to be handed to the channel of a mailbox.</summary>
/// <param name="MessageId">The Message-ID, without angle brackets.</param>
/// <param name="From">The mailbox address.</param>
/// <param name="To">The recipients.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The plain text.</param>
/// <param name="Attachments">The files.</param>
/// <param name="Source">The full MIME source.</param>
public sealed record OutboundMail(
    string MessageId,
    string From,
    IReadOnlyList<string> To,
    string Subject,
    string Body,
    IReadOnlyList<OutboundAttachment> Attachments,
    ReadOnlyMemory<byte> Source);
