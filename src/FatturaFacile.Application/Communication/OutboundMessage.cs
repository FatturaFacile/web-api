// <copyright file="OutboundMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A message to dispatch and what the log keeps about it.</summary>
/// <param name="Channel">The channel.</param>
/// <param name="Recipient">The recipient.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The text, never stored.</param>
/// <param name="TemplateCode">The template code.</param>
/// <param name="Locale">The language of the template.</param>
public sealed record OutboundMessage(string Channel, string Recipient, string Subject, string Body, string? TemplateCode = null, string? Locale = null)
{
    /// <summary>Gets a value indicating whether the body of an e-mail is HTML.</summary>
    public bool IsHtml { get; init; }

    /// <summary>Gets the kind of message.</summary>
    public string MessageType { get; init; } = Domain.Communication.DeliveryMessageTypes.Message;

    /// <summary>Gets the type of the sent document.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets the sent document.</summary>
    public Guid? DocumentId { get; init; }

    /// <summary>Gets the attached file.</summary>
    public TransportAttachment? Attachment { get; init; }
}
