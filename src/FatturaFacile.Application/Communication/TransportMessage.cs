// <copyright file="TransportMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A message handed to a driver.</summary>
/// <param name="Driver">The driver.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Recipient">The recipient.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The text.</param>
/// <param name="Credentials">The credentials of the channel in clear.</param>
/// <param name="Attachment">The attached file, carried by e-mail only.</param>
public sealed record TransportMessage(
    string Driver,
    string Channel,
    string Recipient,
    string Subject,
    string Body,
    IReadOnlyDictionary<string, string> Credentials,
    TransportAttachment? Attachment = null)
{
    /// <summary>Gets a value indicating whether the body of an e-mail is HTML.</summary>
    public bool IsHtml { get; init; }
}
