// <copyright file="UpdateRecruitingConfigurationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="UpdateRecruitingConfigurationCommand"/>.</summary>
public sealed partial class UpdateRecruitingConfigurationCommandValidator : AbstractValidator<UpdateRecruitingConfigurationCommand>
{
    /// <summary>The months an application can be kept.</summary>
    public static readonly int[] AllowedRetentionMonths = [6, 12];

    /// <summary>Initializes a new instance of the <see cref="UpdateRecruitingConfigurationCommandValidator"/> class.</summary>
    /// <param name="slugs">The settings of every company, to keep the slugs unique.</param>
    /// <param name="tenants">The active company.</param>
    public UpdateRecruitingConfigurationCommandValidator(ICrossTenantReader<RecruitingCareersSettings> slugs, Application.Abstractions.ITenantProvider tenants)
    {
        ArgumentNullException.ThrowIfNull(slugs);
        ArgumentNullException.ThrowIfNull(tenants);
        this.Check<UpdateRecruitingConfigurationCommand>((command, failures) =>
        {
            if (command.Careers.Or(fallback: null) is { } careers)
            {
                CheckCareers(failures, careers);
            }

            if (command.RetentionMonths.HasValue && (command.RetentionMonths.Value is not { } months || !AllowedRetentionMonths.Contains(months)))
            {
                ContractRules.Add(failures, "retention.default_months", command.RetentionMonths.Value is null ? "The retention.default months field must be an integer." : "The selected retention.default months is invalid.");
            }

            CheckStages(failures, command.PipelineStages);
        });
        this.CheckLookups<UpdateRecruitingConfigurationCommand>(async (command, failures, cancellationToken) =>
        {
            if (command.Careers.Or(fallback: null)?.Slug.Or(fallback: null) is { Length: > 0 } slug
                && await slugs.CountAsync(x => x.CareersSlug == slug && x.TenantId != tenants.TenantId, cancellationToken).ConfigureAwait(false) > 0)
            {
                ContractRules.Add(failures, "careers.slug", "The careers.slug has already been taken.");
            }
        });
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SlugPattern { get; }

    private static void CheckCareers(ICollection<ValidationFailure> failures, CareersSettingsInput careers)
    {
        if (careers.Enabled.HasValue && careers.Enabled.Value is null)
        {
            ContractRules.Add(failures, "careers.enabled", "The careers.enabled field must be true or false.");
        }

        CheckSlug(failures, careers.Slug);
        ContractRules.Text(failures, "careers.company_name", careers.CompanyName, Presence.Optional, 150);
        CheckTexts(failures, "careers.intro", careers.Intro, 10_000);
        CheckTexts(failures, "careers.privacy_notice", careers.PrivacyNotice, 20_000);
        ContractRules.Text(failures, "careers.privacy_policy_url", careers.PrivacyPolicyUrl, Presence.Optional, 255);
        if (careers.PrivacyPolicyUrl.Or(fallback: null) is { } url && !IsUrl(url))
        {
            ContractRules.Add(failures, "careers.privacy_policy_url", "The careers.privacy policy url field must be a valid URL.");
        }

        ContractRules.Text(failures, "careers.consent_text_version", careers.ConsentTextVersion, Presence.RequiredWhenSent, 60);
    }

    private static void CheckSlug(ICollection<ValidationFailure> failures, Optional<string?> slug)
    {
        if (slug.Or(fallback: null) is not { Length: > 0 } value)
        {
            return;
        }

        if (value.Length < 3)
        {
            ContractRules.Add(failures, "careers.slug", "The careers.slug field must be at least 3 characters.");
        }
        else if (value.Length > 60)
        {
            ContractRules.Add(failures, "careers.slug", "The careers.slug field must not be greater than 60 characters.");
        }
        else if (!SlugPattern.IsMatch(value))
        {
            ContractRules.Add(failures, "careers.slug", "The careers.slug field format is invalid.");
        }
    }

    private static void CheckTexts(ICollection<ValidationFailure> failures, string field, Optional<IReadOnlyDictionary<string, string?>?> texts, int maxLength)
    {
        if (texts.Or(fallback: null) is not { } map)
        {
            return;
        }

        foreach (var (locale, text) in map)
        {
            if (!RecruitingLocales.All.Contains(locale, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, field, $"The {field} field must not have any other keys than: {string.Join(", ", RecruitingLocales.All)}.");
            }
            else if (text is { } value && value.Length > maxLength)
            {
                ContractRules.Add(failures, $"{field}.{locale}", $"The {field}.{locale} field must not be greater than {maxLength.ToString(CultureInfo.InvariantCulture)} characters.");
            }
        }
    }

    private static void CheckStages(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<PipelineStageInput>?> stages)
    {
        if (stages.Or(fallback: null) is not { } list)
        {
            return;
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < list.Count; index++)
        {
            var stage = list[index];
            var prefix = $"pipeline.stages.{index.ToString(CultureInfo.InvariantCulture)}";
            ContractRules.OneOf(failures, $"{prefix}.stage", stage.Stage, Presence.Required, ApplicationStages.All);
            if (stage.Stage.Or(fallback: null) is { } name && ApplicationStages.All.Contains(name, StringComparer.Ordinal))
            {
                if (!seen.Add(name))
                {
                    ContractRules.Add(failures, $"{prefix}.stage", $"The {prefix}.stage field has a duplicate value.");
                }

                if (!ApplicationStages.Configurable.Contains(name, StringComparer.Ordinal) && stage.Enabled.HasValue && stage.Enabled.Value != true)
                {
                    ContractRules.Add(failures, $"{prefix}.enabled", $"The stage '{name}' cannot be disabled.");
                }
            }

            CheckLabels(failures, prefix, stage.Labels);
        }
    }

    private static void CheckLabels(ICollection<ValidationFailure> failures, string prefix, Optional<IReadOnlyDictionary<string, string?>?> labels)
    {
        if (labels.Or(fallback: null) is not { } map)
        {
            return;
        }

        foreach (var (locale, label) in map)
        {
            if (!RecruitingLocales.All.Contains(locale, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, $"{prefix}.labels", $"The {prefix}.labels field must not have any other keys than: {string.Join(", ", RecruitingLocales.All)}.");
            }
            else if (label is { Length: > 60 })
            {
                ContractRules.Add(failures, $"{prefix}.labels.{locale}", $"The {prefix}.labels.{locale} field must not be greater than 60 characters.");
            }
        }
    }

    private static bool IsUrl(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) && (string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.Ordinal) || string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal));
}
