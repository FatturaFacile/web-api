// <copyright file="ReceiveInboundEmailCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Turns the attachments of an e-mail sent to the inbound address of a company into extraction jobs.</summary>
/// <param name="To">The recipients of the message.</param>
/// <param name="From">The sender of the message.</param>
/// <param name="Subject">The subject of the message.</param>
/// <param name="MessageId">The identifier of the message; an attachment of the same message is never stored twice.</param>
/// <param name="Attachments">The attachments.</param>
public sealed record ReceiveInboundEmailCommand(string? To, string? From, string? Subject, string? MessageId, IReadOnlyList<OcrInboundAttachment>? Attachments)
    : ICommand<OcrInboundEmailResultDto>;
