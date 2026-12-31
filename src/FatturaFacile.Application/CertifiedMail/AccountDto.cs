// <copyright file="AccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// A certified mailbox. Secrets are never returned.
/// </summary>
public sealed class AccountDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the provider type.</summary>
    public string ProviderType { get; set; } = string.Empty;

    /// <summary>Gets or sets the preset.</summary>
    public string Preset { get; set; } = string.Empty;

    /// <summary>Gets or sets the jurisdiction.</summary>
    public string Jurisdiction { get; set; } = string.Empty;

    /// <summary>Gets or sets the address.</summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>Gets or sets the IMAP host.</summary>
    public string? ImapHost { get; set; }

    /// <summary>Gets or sets the IMAP port.</summary>
    public int? ImapPort { get; set; }

    /// <summary>Gets or sets the IMAP encryption.</summary>
    public string ImapEncryption { get; set; } = string.Empty;

    /// <summary>Gets or sets the SMTP host.</summary>
    public string? SmtpHost { get; set; }

    /// <summary>Gets or sets the SMTP port.</summary>
    public int? SmtpPort { get; set; }

    /// <summary>Gets or sets the SMTP encryption.</summary>
    public string SmtpEncryption { get; set; } = string.Empty;

    /// <summary>Gets or sets the login name.</summary>
    public string? Username { get; set; }

    /// <summary>Gets or sets a value indicating whether a password is stored.</summary>
    public bool HasPassword { get; set; }

    /// <summary>Gets or sets the platform API address.</summary>
    public string? ApiBaseUrl { get; set; }

    /// <summary>Gets or sets a value indicating whether an API key is stored.</summary>
    public bool HasApiKey { get; set; }

    /// <summary>Gets or sets the certificate subject.</summary>
    public string? OrganizationCertificateSubject { get; set; }

    /// <summary>Gets or sets the compliance flags.</summary>
    public ComplianceFlagsDto ComplianceFlags { get; set; } = new();

    /// <summary>Gets or sets the polling interval.</summary>
    public int PollingIntervalMinutes { get; set; }

    /// <summary>Gets or sets the default person.</summary>
    public Guid? DefaultAssigneeUserId { get; set; }

    /// <summary>Gets or sets the default role.</summary>
    public string? DefaultAssigneeRole { get; set; }

    /// <summary>Gets or sets a value indicating whether messages are queued for preservation.</summary>
    public bool AutoArchive { get; set; }

    /// <summary>Gets or sets a value indicating whether the mailbox is read.</summary>
    public bool IsActive { get; set; }

    /// <summary>Gets or sets the connection status.</summary>
    public string ConnectionStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the last read.</summary>
    public DateTime? LastSyncAt { get; set; }

    /// <summary>Gets or sets the last error key.</summary>
    public string? LastError { get; set; }

    /// <summary>Gets or sets the creation.</summary>
    public DateTime? CreatedAt { get; set; }
}
