// <copyright file="SaveAccountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.CertifiedMail;
using FluentValidation;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Rules of a mailbox. Mail servers must be public hosts: the server connects to them on behalf of the company.
/// </summary>
public sealed partial class SaveAccountCommandValidator : AbstractValidator<SaveAccountCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveAccountCommandValidator"/> class.</summary>
    /// <param name="hosts">The public host check.</param>
    /// <param name="users">The users.</param>
    public SaveAccountCommandValidator(IPublicHostChecker hosts, IUserDirectory users)
    {
        _ = RuleFor(c => c.Name.Value).NotEmpty().OverridePropertyName("name").When(c => c.Id is null || c.Name.HasValue);
        _ = RuleFor(c => c.Name.Value).MaximumLength(120).OverridePropertyName("name");
        _ = RuleFor(c => c.ProviderType.Value).NotEmpty().OverridePropertyName("provider_type")
            .When(c => c.Id is null && string.IsNullOrEmpty(c.Preset.Value));
        _ = RuleFor(c => c.ProviderType.Value)
            .Must(v => v is null || CertifiedMailVocabulary.ProviderTypes.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected provider type is invalid.").OverridePropertyName("provider_type");
        _ = RuleFor(c => c.Preset.Value)
            .Must(v => v is null || MailboxPresets.Find(v) is not null)
            .WithMessage("The selected preset is invalid.").OverridePropertyName("preset");
        _ = RuleFor(c => c.Address.Value).NotEmpty().OverridePropertyName("address").When(c => c.Id is null || c.Address.HasValue);
        _ = RuleFor(c => c.Address.Value).EmailAddress().MaximumLength(190).OverridePropertyName("address")
            .When(c => !string.IsNullOrEmpty(c.Address.Value));
        Host(c => c.ImapHost, "imap_host", hosts);
        Host(c => c.SmtpHost, "smtp_host", hosts);
        _ = RuleFor(c => c.ImapPort.Value).InclusiveBetween(1, 65535).OverridePropertyName("imap_port").When(c => c.ImapPort.Value is not null);
        _ = RuleFor(c => c.SmtpPort.Value).InclusiveBetween(1, 65535).OverridePropertyName("smtp_port").When(c => c.SmtpPort.Value is not null);
        _ = RuleFor(c => c.ImapEncryption.Value).Must(IsEncryption).WithMessage("The selected IMAP encryption is invalid.").OverridePropertyName("imap_encryption");
        _ = RuleFor(c => c.SmtpEncryption.Value).Must(IsEncryption).WithMessage("The selected SMTP encryption is invalid.").OverridePropertyName("smtp_encryption");
        _ = RuleFor(c => c.Username.Value).MaximumLength(190).OverridePropertyName("username");
        _ = RuleFor(c => c.Password.Value).MaximumLength(500).OverridePropertyName("password");
        _ = RuleFor(c => c.ApiBaseUrl.Value)
            .Must(v => string.IsNullOrEmpty(v) || (v.Length <= 255 && Uri.TryCreate(v, UriKind.Absolute, out var uri) && string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)))
            .WithMessage("The api base url must be a valid HTTPS URL.").OverridePropertyName("api_base_url");
        _ = RuleFor(c => c.ApiKey.Value).MaximumLength(2000).OverridePropertyName("api_key");
        _ = RuleFor(c => c.OrganizationCertificate.Value).MaximumLength(20000).OverridePropertyName("organization_certificate");
        _ = RuleFor(c => c.PollingIntervalMinutes.Value).InclusiveBetween(5, 1440).OverridePropertyName("polling_interval_minutes")
            .When(c => c.PollingIntervalMinutes.Value is not null);
        _ = RuleFor(c => c.DefaultAssigneeRole.Value).MaximumLength(40).OverridePropertyName("default_assignee_role");
        _ = RuleFor(c => c.DefaultAssigneeUserId.Value)
            .MustAsync(async (id, cancellationToken) => await users.FindAsync(id!.Value, cancellationToken).ConfigureAwait(false) is not null)
            .WithMessage("The selected default assignee user id is invalid.").OverridePropertyName("default_assignee_user_id")
            .When(c => c.DefaultAssigneeUserId.Value is not null);
    }

    [GeneratedRegex("^[A-Za-z0-9.-]+$", RegexOptions.None, 1000)]
    private static partial Regex HostName { get; }

    private static bool IsEncryption(string? value) =>
        value is null || string.Equals(value, "ssl", StringComparison.Ordinal) || string.Equals(value, "tls", StringComparison.Ordinal);

    private void Host(Func<SaveAccountCommand, Optional<string?>> field, string name, IPublicHostChecker hosts)
    {
        _ = RuleFor(c => field(c).Value).MaximumLength(190).OverridePropertyName(name);
        _ = RuleFor(c => field(c).Value)
            .MustAsync(async (host, cancellationToken) => HostName.IsMatch(host!)
                && await hosts.IsAllowedAsync(host!, cancellationToken).ConfigureAwait(false))
            .WithMessage("The server must be a public host name.").OverridePropertyName(name)
            .When(c => !string.IsNullOrEmpty(field(c).Value));
    }
}
