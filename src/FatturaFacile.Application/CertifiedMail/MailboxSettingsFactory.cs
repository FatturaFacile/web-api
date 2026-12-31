// <copyright file="MailboxSettingsFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.CertifiedMail;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Decrypts the secrets of a mailbox for a connector.
/// </summary>
public static class MailboxSettingsFactory
{
    /// <summary>Builds the settings.</summary>
    /// <param name="account">The mailbox.</param>
    /// <param name="secrets">The secret protector.</param>
    /// <returns>The settings.</returns>
    public static MailboxSettings Create(CertifiedMailAccount account, ISecretProtector secrets)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(secrets);
        return new MailboxSettings
        {
            ProviderType = account.ProviderType,
            ImapHost = account.ImapHost,
            ImapPort = account.ImapPort,
            ImapEncryption = account.ImapEncryption,
            SmtpHost = account.SmtpHost,
            SmtpPort = account.SmtpPort,
            SmtpEncryption = account.SmtpEncryption,
            Username = account.Username,
            Password = account.PasswordProtected is { } password ? secrets.Unprotect(password) : null,
            ApiBaseUrl = account.ApiBaseUrl,
            ApiKey = account.ApiKeyProtected is { } key ? secrets.Unprotect(key) : null,
            UidValidity = account.UidValidity,
            LastUid = account.LastUid,
            ApiWatermark = account.ApiWatermark,
        };
    }
}
