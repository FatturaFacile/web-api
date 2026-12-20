// <copyright file="SavePreservationConfigurationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.DigitalPreservation;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Checks the digital preservation configuration.</summary>
public sealed class SavePreservationConfigurationCommandValidator : AbstractValidator<SavePreservationConfigurationCommand>
{
    /// <summary>The shortest default retention, in years.</summary>
    public const int MinRetentionYears = 10;

    /// <summary>The longest default retention, in years.</summary>
    public const int MaxRetentionYears = 50;

    /// <summary>The longest name of the officer.</summary>
    public const int MaxOfficerNameLength = 200;

    /// <summary>The longest tax code of the officer.</summary>
    public const int MaxTaxCodeLength = 32;

    /// <summary>The longest address of the authority.</summary>
    public const int MaxUrlLength = 500;

    /// <summary>The most credentials a set holds.</summary>
    public const int MaxCredentialCount = 20;

    /// <summary>The longest name of a credential.</summary>
    public const int MaxCredentialNameLength = 100;

    /// <summary>The longest value of a credential.</summary>
    public const int MaxCredentialLength = 1000;

    /// <summary>Initializes a new instance of the <see cref="SavePreservationConfigurationCommandValidator"/> class.</summary>
    /// <param name="hosts">The check of outbound hosts.</param>
    public SavePreservationConfigurationCommandValidator(IOutboundHostChecker hosts)
    {
        ArgumentNullException.ThrowIfNull(hosts);
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var failures = new List<ValidationFailure>();
            CheckChoice(command.Jurisdiction, "jurisdiction", PreservationJurisdictionModes.All, failures);
            CheckChoice(command.Provider, "provider", PreservationProviders.All, failures);
            CheckChoice(command.AutoSealFrequency, "auto_seal_frequency", PreservationAutoSealFrequencies.All, failures);
            CheckText(command.PreservationOfficerName, "preservation_officer_name", MaxOfficerNameLength, failures);
            CheckText(command.PreservationOfficerTaxCode, "preservation_officer_tax_code", MaxTaxCodeLength, failures);
            CheckCredentials(command.Credentials, "credentials", failures);
            CheckCredentials(command.TsaCredentials, "tsa_credentials", failures);
            CheckYears(command.DefaultRetentionYears, failures);
            if (command.IsActive is null)
            {
                failures.Add(new ValidationFailure("is_active", "The is active field is required."));
            }

            await CheckUrlAsync(command.TsaUrl, hosts, failures, cancellationToken).ConfigureAwait(false);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void CheckChoice(string? value, string field, IReadOnlyList<string> allowed, List<ValidationFailure> failures)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            failures.Add(new ValidationFailure(field, $"The {field.Replace('_', ' ')} field is required."));
        }
        else if (!allowed.Contains(value, StringComparer.Ordinal))
        {
            failures.Add(new ValidationFailure(field, $"The selected {field.Replace('_', ' ')} is invalid."));
        }
    }

    private static void CheckText(string? value, string field, int limit, List<ValidationFailure> failures)
    {
        if (value is { } text && text.Length > limit)
        {
            failures.Add(new ValidationFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must not be greater than {limit} characters.")));
        }
    }

    private static void CheckCredentials(IReadOnlyDictionary<string, string?>? credentials, string field, List<ValidationFailure> failures)
    {
        if (credentials is null)
        {
            return;
        }

        if (credentials.Count > MaxCredentialCount)
        {
            failures.Add(new ValidationFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must not have more than {MaxCredentialCount} items.")));
            return;
        }

        foreach (var (name, value) in credentials)
        {
            if (name.Length is 0 or > MaxCredentialNameLength || (value is { } text && text.Length > MaxCredentialLength))
            {
                failures.Add(new ValidationFailure(field, $"The {field.Replace('_', ' ')} field contains an invalid entry."));
                return;
            }
        }
    }

    private static void CheckYears(int? years, List<ValidationFailure> failures)
    {
        if (years is not { } number)
        {
            failures.Add(new ValidationFailure("default_retention_years", "The default retention years field is required."));
        }
        else if (number < MinRetentionYears)
        {
            failures.Add(new ValidationFailure("default_retention_years", string.Create(CultureInfo.InvariantCulture, $"The default retention years field must be at least {MinRetentionYears}.")));
        }
        else if (number > MaxRetentionYears)
        {
            failures.Add(new ValidationFailure("default_retention_years", string.Create(CultureInfo.InvariantCulture, $"The default retention years field must not be greater than {MaxRetentionYears}.")));
        }
    }

    private static async Task CheckUrlAsync(string? url, IOutboundHostChecker hosts, List<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return;
        }

        if (url.Length > MaxUrlLength)
        {
            failures.Add(new ValidationFailure("tsa_url", string.Create(CultureInfo.InvariantCulture, $"The tsa url field must not be greater than {MaxUrlLength} characters.")));
        }
        else if (!IsHttpsAddress(url, out var uri) || !await hosts.IsPublicHostAsync(uri.IdnHost, cancellationToken).ConfigureAwait(false))
        {
            failures.Add(new ValidationFailure("tsa_url", "The URL must be a public https address."));
        }
    }

    private static bool IsHttpsAddress(string url, [NotNullWhen(true)] out Uri? uri) =>
        Uri.TryCreate(url, UriKind.Absolute, out uri)
        && string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
        && uri.UserInfo.Length == 0
        && !url.Any(ch => char.IsControl(ch) || char.IsWhiteSpace(ch));
}
