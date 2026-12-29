// <copyright file="MailboxSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// What a connector needs to reach a mailbox, with the secrets in clear.
/// </summary>
public sealed class MailboxSettings
{
    /// <summary>Gets or sets the provider type.</summary>
    public string ProviderType { get; set; } = string.Empty;

    /// <summary>Gets or sets the IMAP host.</summary>
    public string? ImapHost { get; set; }

    /// <summary>Gets or sets the IMAP port.</summary>
    public int? ImapPort { get; set; }

    /// <summary>Gets or sets the IMAP encryption (ssl or tls).</summary>
    public string ImapEncryption { get; set; } = "ssl";

    /// <summary>Gets or sets the SMTP host.</summary>
    public string? SmtpHost { get; set; }

    /// <summary>Gets or sets the SMTP port.</summary>
    public int? SmtpPort { get; set; }

    /// <summary>Gets or sets the SMTP encryption (ssl or tls).</summary>
    public string SmtpEncryption { get; set; } = "ssl";

    /// <summary>Gets or sets the login name.</summary>
    public string? Username { get; set; }

    /// <summary>Gets or sets the password.</summary>
    public string? Password { get; set; }

    /// <summary>Gets or sets the platform API address.</summary>
    public string? ApiBaseUrl { get; set; }

    /// <summary>Gets or sets the API key.</summary>
    public string? ApiKey { get; set; }

    /// <summary>Gets or sets the IMAP UIDVALIDITY of the cursor.</summary>
    public long? UidValidity { get; set; }

    /// <summary>Gets or sets the last UID read.</summary>
    public long LastUid { get; set; }

    /// <summary>Gets or sets the platform watermark.</summary>
    public string? ApiWatermark { get; set; }
}
