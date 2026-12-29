// <copyright file="MailboxPreset.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// A mailbox preset of the setup wizard.
/// </summary>
/// <param name="Code">The preset code.</param>
/// <param name="ProviderType">The provider type.</param>
/// <param name="ImapHost">IMAP host.</param>
/// <param name="SmtpHost">SMTP host.</param>
public sealed record MailboxPreset(string Code, string ProviderType, string? ImapHost, string? SmtpHost);
