// <copyright file="SaveAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Adds a mailbox or changes one. A field left out keeps its value; an empty secret keeps the stored one.
/// </summary>
/// <param name="Id">The mailbox to change; null to add.</param>
/// <param name="Name">Display name.</param>
/// <param name="ProviderType">Provider type.</param>
/// <param name="Preset">Setup preset.</param>
/// <param name="Address">Mailbox address.</param>
/// <param name="ImapHost">IMAP host.</param>
/// <param name="ImapPort">IMAP port.</param>
/// <param name="ImapEncryption">ssl or tls for IMAP.</param>
/// <param name="SmtpHost">SMTP host.</param>
/// <param name="SmtpPort">SMTP port.</param>
/// <param name="SmtpEncryption">ssl or tls for SMTP.</param>
/// <param name="Username">Login name.</param>
/// <param name="Password">Password.</param>
/// <param name="ApiBaseUrl">Platform API address.</param>
/// <param name="ApiKey">API key.</param>
/// <param name="OrganizationCertificate">PEM certificate.</param>
/// <param name="ComplianceFlags">zertes, oel_lp, schkg, lp.</param>
/// <param name="PollingIntervalMinutes">Polling interval.</param>
/// <param name="DefaultAssigneeUserId">Default person.</param>
/// <param name="DefaultAssigneeRole">Default role.</param>
/// <param name="AutoArchive">Queue messages for preservation.</param>
/// <param name="IsActive">Read the mailbox.</param>
public sealed record SaveAccountCommand(
    Guid? Id,
    Optional<string?> Name,
    Optional<string?> ProviderType,
    Optional<string?> Preset,
    Optional<string?> Address,
    Optional<string?> ImapHost,
    Optional<int?> ImapPort,
    Optional<string?> ImapEncryption,
    Optional<string?> SmtpHost,
    Optional<int?> SmtpPort,
    Optional<string?> SmtpEncryption,
    Optional<string?> Username,
    Optional<string?> Password,
    Optional<string?> ApiBaseUrl,
    Optional<string?> ApiKey,
    Optional<string?> OrganizationCertificate,
    Optional<IReadOnlyDictionary<string, bool>?> ComplianceFlags,
    Optional<int?> PollingIntervalMinutes,
    Optional<Guid?> DefaultAssigneeUserId,
    Optional<string?> DefaultAssigneeRole,
    Optional<bool?> AutoArchive,
    Optional<bool?> IsActive) : ICommand<AccountDto>;
