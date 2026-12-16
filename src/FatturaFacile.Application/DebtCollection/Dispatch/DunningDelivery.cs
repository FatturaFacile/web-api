// <copyright file="DunningDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dispatch;

/// <summary>A message to hand to a channel: a notice to deliver to an address.</summary>
/// <param name="NoticeId">The notice.</param>
/// <param name="Channel">The channel: email, sms, whatsapp or pec.</param>
/// <param name="Recipient">The e-mail address, phone number or PEC address.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The text.</param>
/// <param name="Locale">The language of the notice.</param>
/// <param name="AttachmentName">The file name of the attachment, if any.</param>
/// <param name="Attachment">The attachment, the PDF of the notice; empty when none.</param>
public sealed record DunningDelivery(
    Guid NoticeId,
    string Channel,
    string Recipient,
    string Subject,
    string Body,
    string Locale,
    string? AttachmentName,
    ReadOnlyMemory<byte> Attachment);
