// <copyright file="MailboxFetch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Result of a mailbox poll.
/// </summary>
/// <param name="Messages">The messages, oldest first.</param>
/// <param name="LastUid">The last UID read.</param>
/// <param name="UidValidity">The IMAP UIDVALIDITY.</param>
/// <param name="Watermark">The platform watermark.</param>
public sealed record MailboxFetch(IReadOnlyList<FetchedMessage> Messages, long LastUid, long? UidValidity, string? Watermark);
