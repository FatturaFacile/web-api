// <copyright file="CertifiedMailAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// A certified mailbox: PEC or REM over IMAP/S and SMTP/S, or a Swiss platform ("certified_mail_accounts").
/// </summary>
public sealed class CertifiedMailAccount : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the display name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the provider type.</summary>
    public string ProviderType { get; set; } = CertifiedMailVocabulary.PecIt;

    /// <summary>Gets or sets the setup preset.</summary>
    public string Preset { get; set; } = "custom";

    /// <summary>Gets or sets the jurisdiction.</summary>
    public string Jurisdiction { get; set; } = CertifiedMailVocabulary.Italy;

    /// <summary>Gets or sets the mailbox address.</summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>Gets or sets the IMAP host.</summary>
    public string? ImapHost { get; set; }

    /// <summary>Gets or sets the IMAP port.</summary>
    public int? ImapPort { get; set; }

    /// <summary>Gets or sets the IMAP encryption.</summary>
    public string ImapEncryption { get; set; } = "ssl";

    /// <summary>Gets or sets the SMTP host.</summary>
    public string? SmtpHost { get; set; }

    /// <summary>Gets or sets the SMTP port.</summary>
    public int? SmtpPort { get; set; }

    /// <summary>Gets or sets the SMTP encryption.</summary>
    public string SmtpEncryption { get; set; } = "ssl";

    /// <summary>Gets or sets the login name.</summary>
    public string? Username { get; set; }

    /// <summary>Gets or sets the encrypted password.</summary>
    public string? PasswordProtected { get; set; }

    /// <summary>Gets or sets the platform API address.</summary>
    public string? ApiBaseUrl { get; set; }

    /// <summary>Gets or sets the encrypted API key.</summary>
    public string? ApiKeyProtected { get; set; }

    /// <summary>Gets or sets the encrypted organization certificate.</summary>
    public string? OrganizationCertificateProtected { get; set; }

    /// <summary>Gets or sets the subject of the organization certificate.</summary>
    public string? OrganizationCertificateSubject { get; set; }

    /// <summary>Gets or sets a value indicating whether ZertES applies.</summary>
    public bool ComplianceZertes { get; set; }

    /// <summary>Gets or sets a value indicating whether OEl-LP applies.</summary>
    public bool ComplianceOelLp { get; set; }

    /// <summary>Gets or sets a value indicating whether SchKG applies.</summary>
    public bool ComplianceSchkg { get; set; }

    /// <summary>Gets or sets a value indicating whether LP applies.</summary>
    public bool ComplianceLp { get; set; }

    /// <summary>Gets or sets the polling interval in minutes.</summary>
    public int PollingIntervalMinutes { get; set; } = 15;

    /// <summary>Gets or sets the default person in charge.</summary>
    public Guid? DefaultAssigneeUserId { get; set; }

    /// <summary>Gets or sets the default role in charge.</summary>
    public string? DefaultAssigneeRole { get; set; }

    /// <summary>Gets or sets a value indicating whether messages are queued for preservation.</summary>
    public bool AutoArchive { get; set; }

    /// <summary>Gets or sets a value indicating whether the mailbox is read.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the IMAP UIDVALIDITY cursor.</summary>
    public long? UidValidity { get; set; }

    /// <summary>Gets or sets the last IMAP UID read.</summary>
    public long LastUid { get; set; }

    /// <summary>Gets or sets the platform watermark.</summary>
    public string? ApiWatermark { get; set; }

    /// <summary>Gets or sets the connection status.</summary>
    public string ConnectionStatus { get; set; } = CertifiedMailVocabulary.ConnectionNever;

    /// <summary>Gets or sets the last read.</summary>
    public DateTime? LastSyncAt { get; set; }

    /// <summary>Gets or sets the key of the last error.</summary>
    public string? LastError { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
