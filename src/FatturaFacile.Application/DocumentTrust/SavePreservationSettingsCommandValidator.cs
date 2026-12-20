// <copyright file="SavePreservationSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.DocumentTrust;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="SavePreservationSettingsCommand"/>.</summary>
public sealed class SavePreservationSettingsCommandValidator : AbstractValidator<SavePreservationSettingsCommand>
{
    /// <summary>The longest notes.</summary>
    public const int MaxNotesLength = 1000;

    /// <summary>The longest address of the authority.</summary>
    public const int MaxUrlLength = 2048;

    /// <summary>The longest credential.</summary>
    public const int MaxCredentialLength = 255;

    /// <summary>The longest name of the provider.</summary>
    public const int MaxProviderLength = 120;

    /// <summary>Initializes a new instance of the <see cref="SavePreservationSettingsCommandValidator"/> class.</summary>
    /// <param name="hosts">The check of outbound hosts.</param>
    public SavePreservationSettingsCommandValidator(IOutboundHostChecker hosts)
    {
        ArgumentNullException.ThrowIfNull(hosts);
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var failures = new List<ValidationFailure>();
            CheckYears(command, failures);
            CheckText(command.Notes, "notes", MaxNotesLength, failures);
            if (command.Timestamp.HasValue && command.Timestamp.Value is { } timestamp)
            {
                await CheckTimestampAsync(timestamp, hosts, failures, cancellationToken).ConfigureAwait(false);
            }

            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void CheckYears(SavePreservationSettingsCommand command, List<ValidationFailure> failures)
    {
        if (!command.RetentionYears.HasValue || command.RetentionYears.Value is not { } years)
        {
            return;
        }

        foreach (var (name, value) in years)
        {
            var field = "retention_years." + name;
            if (!PreservationDocumentClasses.All.Contains(name, StringComparer.Ordinal))
            {
                failures.Add(new ValidationFailure(field, $"The selected {field.Replace('_', ' ')} is invalid."));
            }
            else if (value is not { } number)
            {
                failures.Add(new ValidationFailure(field, $"The {field.Replace('_', ' ')} field must be an integer."));
            }
            else if (number < PreservationRetention.MinYears)
            {
                failures.Add(new ValidationFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must be at least {PreservationRetention.MinYears}.")));
            }
            else if (number > PreservationRetention.MaxYears)
            {
                failures.Add(new ValidationFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must not be greater than {PreservationRetention.MaxYears}.")));
            }
        }
    }

    private static void CheckText(Optional<string?> value, string field, int limit, List<ValidationFailure> failures)
    {
        if (value.HasValue && value.Value is { } text && text.Length > limit)
        {
            failures.Add(new ValidationFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must not be greater than {limit} characters.")));
        }
    }

    private static async Task CheckTimestampAsync(PreservationTimestampInput input, IOutboundHostChecker hosts, List<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        CheckText(input.TsaUsername, "timestamp.tsa_username", MaxCredentialLength, failures);
        CheckText(input.TsaPassword, "timestamp.tsa_password", MaxCredentialLength, failures);
        CheckText(input.TsaProviderName, "timestamp.tsa_provider_name", MaxProviderLength, failures);
        if (!input.TsaUrl.HasValue || input.TsaUrl.Value is not { } url)
        {
            return;
        }

        if (url.Length > MaxUrlLength)
        {
            failures.Add(new ValidationFailure("timestamp.tsa_url", string.Create(CultureInfo.InvariantCulture, $"The timestamp.tsa url field must not be greater than {MaxUrlLength} characters.")));
        }
        else if (!IsHttpsAddress(url, out var uri) || !await hosts.IsPublicHostAsync(uri.IdnHost, cancellationToken).ConfigureAwait(false))
        {
            failures.Add(new ValidationFailure("timestamp.tsa_url", "The URL must be a public https address."));
        }
    }

    private static bool IsHttpsAddress(string url, [NotNullWhen(true)] out Uri? uri) =>
        Uri.TryCreate(url, UriKind.Absolute, out uri)
        && string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
        && uri.UserInfo.Length == 0
        && !url.Any(ch => char.IsControl(ch) || char.IsWhiteSpace(ch));
}
