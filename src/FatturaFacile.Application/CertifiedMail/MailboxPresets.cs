// <copyright file="MailboxPresets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// The presets of the PEC providers and of the Swiss platforms. All use IMAP/S on 993 and SMTP/S on 465.
/// </summary>
public static class MailboxPresets
{
    /// <summary>The IMAP/S port.</summary>
    public const int ImapPort = 993;

    /// <summary>The SMTP/S port.</summary>
    public const int SmtpPort = 465;

    /// <summary>Gets the presets.</summary>
    public static IReadOnlyList<MailboxPreset> All { get; } =
    [
        new("aruba", CertifiedMailVocabulary.PecIt, "imaps.pec.aruba.it", "smtps.pec.aruba.it"),
        new("legalmail", CertifiedMailVocabulary.PecIt, "mbox.cert.legalmail.it", "sendm.cert.legalmail.it"),
        new("namirial", CertifiedMailVocabulary.PecIt, "imaps.sicurezzapostale.it", "smtps.sicurezzapostale.it"),
        new("register", CertifiedMailVocabulary.PecIt, "imaps.pec.register.it", "smtps.pec.register.it"),
        new("postecert", CertifiedMailVocabulary.PecIt, "imaps.postecert.it", "relay.postecert.it"),
        new("custom", CertifiedMailVocabulary.PecIt, ImapHost: null, SmtpHost: null),
        new("incamail", CertifiedMailVocabulary.IncaMailCh, ImapHost: null, SmtpHost: null),
        new("privasphere", CertifiedMailVocabulary.PrivaSphereCh, ImapHost: null, SmtpHost: null),
    ];

    /// <summary>Finds a preset.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The preset, or null.</returns>
    public static MailboxPreset? Find(string? code) => All.FirstOrDefault(p => string.Equals(p.Code, code, StringComparison.Ordinal));
}
