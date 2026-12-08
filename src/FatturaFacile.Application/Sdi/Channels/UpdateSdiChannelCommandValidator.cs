// <copyright file="UpdateSdiChannelCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Sdi;
using FluentValidation;

namespace FatturaFacile.Application.Sdi.Channels;

/// <summary>
/// Validates <see cref="UpdateSdiChannelCommand"/>. Mail hosts must be public, so the settings cannot probe internal services.
/// </summary>
public sealed partial class UpdateSdiChannelCommandValidator : AbstractValidator<UpdateSdiChannelCommand>
{
    private const int TextMaxLength = 255;
    private const int SecretMinLength = 16;
    private static readonly int[] SmtpPorts = [465, 587, 25];
    private static readonly int[] ImapPorts = [993, 143];
    private static readonly string[] CredentialEmailKeys = ["email"];

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateSdiChannelCommandValidator"/> class.
    /// </summary>
    /// <param name="hosts">Checks the mail hosts.</param>
    public UpdateSdiChannelCommandValidator(IPublicHostChecker hosts)
    {
        ArgumentNullException.ThrowIfNull(hosts);
        _ = RuleFor(c => c.Channel)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The channel field is required.")
            .Must(channel => SdiChannels.All.Contains(channel, StringComparer.Ordinal))
            .WithMessage("The selected channel is invalid.")
            .OverridePropertyName("channel");
        _ = RuleFor(c => c.Environment)
            .Must(value => value.Value is not null && SdiEnvironments.All.Contains(value.Value, StringComparer.Ordinal))
            .WithMessage("The selected environment is invalid.")
            .When(c => c.Environment.HasValue)
            .OverridePropertyName("environment");

        RequiredForPec(c => c.PecEmail, "pec_email", "pec email");
        RequiredForPec(c => c.PecSmtpHost, "pec_smtp_host", "pec smtp host");
        RequiredForPec(c => c.PecImapHost, "pec_imap_host", "pec imap host");
        RequiredForPec(c => c.PecUsername, "pec_username", "pec username");

        _ = RuleFor(c => c.PecEmail)
            .EmailAddress()
            .WithMessage("The pec email field must be a valid email address.")
            .MaximumLength(TextMaxLength)
            .WithMessage("The pec email field must not be greater than 255 characters.")
            .OverridePropertyName("pec_email");
        PublicHost(c => c.PecSmtpHost, "pec_smtp_host", "pec smtp host", hosts);
        PublicHost(c => c.PecImapHost, "pec_imap_host", "pec imap host", hosts);
        _ = RuleFor(c => c.PecSmtpPort)
            .Must(port => port is null || SmtpPorts.Contains(port.Value))
            .WithMessage("The selected pec smtp port is invalid.")
            .OverridePropertyName("pec_smtp_port");
        _ = RuleFor(c => c.PecImapPort)
            .Must(port => port is null || ImapPorts.Contains(port.Value))
            .WithMessage("The selected pec imap port is invalid.")
            .OverridePropertyName("pec_imap_port");
        _ = RuleFor(c => c.PecUsername)
            .MaximumLength(TextMaxLength)
            .WithMessage("The pec username field must not be greater than 255 characters.")
            .OverridePropertyName("pec_username");
        _ = RuleFor(c => c.PecPassword)
            .MaximumLength(TextMaxLength)
            .WithMessage("The pec password field must not be greater than 255 characters.")
            .OverridePropertyName("pec_password");
        _ = RuleFor(c => c.PecAddress)
            .Must(address => address is null || SdiAddress.IsMatch(address))
            .WithMessage("The pec address field format is invalid.")
            .OverridePropertyName("pec_address");
        foreach (var key in CredentialEmailKeys)
        {
            _ = RuleFor(c => Credential(c, key))
                .EmailAddress()
                .WithMessage("The credentials.email field must be a valid email address.")
                .OverridePropertyName("credentials." + key);
        }

        _ = RuleFor(c => c.WebhookSecret)
            .Length(SecretMinLength, TextMaxLength)
            .WithMessage("The webhook secret field must be between 16 and 255 characters.")
            .OverridePropertyName("webhook_secret");
        _ = RuleFor(c => c.ZeroRateNature)
            .Must(nature => nature.Value is null || Nature.IsMatch(nature.Value))
            .WithMessage("The zero rate nature field format is invalid.")
            .When(c => c.ZeroRateNature.HasValue)
            .OverridePropertyName("zero_rate_nature");
    }

    [GeneratedRegex(@"^sdi[0-9]+@pec\.fatturapa\.it\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SdiAddress { get; }

    [GeneratedRegex(@"^N[1-7](\.[0-9]{1,2})?\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Nature { get; }

    private static string? Credential(UpdateSdiChannelCommand command, string key) =>
        command.Credentials is not null && command.Credentials.TryGetValue(key, out var value) ? value : null;

    private void RequiredForPec(System.Linq.Expressions.Expression<Func<UpdateSdiChannelCommand, string?>> field, string name, string label) =>
        _ = RuleFor(field)
            .NotEmpty()
            .WithMessage($"The {label} field is required when channel is pec.")
            .When(c => string.Equals(c.Channel, SdiChannels.Pec, StringComparison.Ordinal))
            .OverridePropertyName(name);

    private void PublicHost(System.Linq.Expressions.Expression<Func<UpdateSdiChannelCommand, string?>> field, string name, string label, IPublicHostChecker hosts) =>
        _ = RuleFor(field)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(TextMaxLength)
            .WithMessage($"The {label} field must not be greater than 255 characters.")
            .MustAsync(async (host, token) => string.IsNullOrEmpty(host) || await hosts.IsAllowedAsync(host, token).ConfigureAwait(false))
            .WithMessage($"The {name} must be a public host name.")
            .OverridePropertyName(name);
}
