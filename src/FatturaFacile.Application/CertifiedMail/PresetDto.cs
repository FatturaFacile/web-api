// <copyright file="PresetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// A mailbox preset of the setup wizard.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Label">The label.</param>
/// <param name="ProviderType">The provider type.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="ImapHost">IMAP host.</param>
/// <param name="ImapPort">IMAP port.</param>
/// <param name="SmtpHost">SMTP host.</param>
/// <param name="SmtpPort">SMTP port.</param>
public sealed record PresetDto(string Code, string Label, string ProviderType, string Jurisdiction, string? ImapHost, int ImapPort, string? SmtpHost, int SmtpPort);
