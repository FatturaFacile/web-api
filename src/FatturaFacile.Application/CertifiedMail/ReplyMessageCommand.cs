// <copyright file="ReplyMessageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Sends a certified reply through the mailbox the act came in on.</summary>
/// <param name="Id">The act.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The text.</param>
/// <param name="TemplateId">The template the text started from.</param>
/// <param name="ToAddresses">The recipients; the sender of the act when empty.</param>
/// <param name="Attachments">The files.</param>
public sealed record ReplyMessageCommand(
    Guid Id,
    string? Subject,
    string? Body,
    Guid? TemplateId,
    IReadOnlyList<string> ToAddresses,
    IReadOnlyList<OutboundAttachment> Attachments) : ICommand<MessageDetailDto>;
