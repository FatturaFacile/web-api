// <copyright file="OutgoingMail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Mail;

/// <summary>A message for one recipient.</summary>
/// <param name="To">The address of the recipient.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The text.</param>
public sealed record OutgoingMail(string To, string Subject, string Body)
{
    /// <summary>Gets the display name of the recipient.</summary>
    public string? ToName { get; init; }

    /// <summary>Gets a value indicating whether the body is HTML.</summary>
    public bool IsHtml { get; init; }

    /// <summary>Gets the attached files.</summary>
    public IReadOnlyList<MailAttachment> Attachments { get; init; } = [];
}
