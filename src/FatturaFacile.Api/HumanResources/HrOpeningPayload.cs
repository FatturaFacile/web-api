// <copyright file="HrOpeningPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Recruiting;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the request bodies of the job openings, the recruiting settings and the job offers.</summary>
public static class HrOpeningPayload
{
    /// <summary>Reads the body of <see cref="CreateJobOpeningCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateJobOpeningCommand> CreateAsync(JsonElement body, IValidator<CreateJobOpeningCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new CreateJobOpeningCommand(Input(reader, body)), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateJobOpeningCommand"/>.</summary>
    /// <param name="id">The opening, from the route.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateJobOpeningCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateJobOpeningCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new UpdateJobOpeningCommand(id, Input(reader, body)), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="PublishJobOpeningCommand"/>.</summary>
    /// <param name="id">The opening, from the route.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PublishJobOpeningCommand> PublishAsync(Guid id, JsonElement body, IValidator<PublishJobOpeningCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new PublishJobOpeningCommand(id, reader.ReadBoolean(body, "internal_only")), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CloseJobOpeningCommand"/>.</summary>
    /// <param name="id">The opening, from the route.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CloseJobOpeningCommand> CloseAsync(Guid id, JsonElement body, IValidator<CloseJobOpeningCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new CloseJobOpeningCommand(id, reader.ReadString(body, "outcome")), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="MarkJobOfferSignedCommand"/>.</summary>
    /// <param name="id">The offer, from the route.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<MarkJobOfferSignedCommand> SignedAsync(Guid id, JsonElement body, IValidator<MarkJobOfferSignedCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new MarkJobOfferSignedCommand(id, reader.ReadDate(body, "signed_at")), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateRecruitingConfigurationCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRecruitingConfigurationCommand> ConfigurationAsync(JsonElement body, IValidator<UpdateRecruitingConfigurationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRecruitingConfigurationCommand
        {
            Careers = Careers(reader, body),
            RetentionMonths = Retention(reader, body),
            PipelineStages = Stages(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static JobOpeningInput Input(JsonFieldReader reader, JsonElement body) => new()
    {
        PositionId = reader.ReadGuid(body, "position_id"),
        LocationSite = reader.ReadString(body, "location_site"),
        EmploymentType = reader.ReadString(body, "employment_type"),
        OpeningsCount = reader.ReadInt(body, "openings_count"),
        SalaryRangePublic = reader.ReadStructure(body, "salary_range_public"),
        PublishedLanguages = reader.ReadStringList(body, "published_languages"),
        Translations = reader.ReadStructure(body, "translations"),
        ClosesAt = reader.ReadDateOnly(body, "closes_at"),
    };

    private static Optional<CareersSettingsInput?> Careers(JsonFieldReader reader, JsonElement body)
    {
        var section = reader.ReadStructure(body, "careers");
        var sent = section.Value is { ValueKind: JsonValueKind.Object } careers ? CareersOf(reader, careers) : null;
        return section.HasValue ? new Optional<CareersSettingsInput?>(sent) : default;
    }

    private static CareersSettingsInput CareersOf(JsonFieldReader reader, JsonElement careers) =>
        new()
        {
            Enabled = reader.ReadBoolean(careers, "enabled", "careers.enabled"),
            Slug = reader.ReadString(careers, "slug", "careers.slug"),
            CompanyName = reader.ReadString(careers, "company_name", "careers.company_name"),
            Intro = reader.ReadStringMap(careers, "intro"),
            PrivacyNotice = reader.ReadStringMap(careers, "privacy_notice"),
            PrivacyPolicyUrl = reader.ReadString(careers, "privacy_policy_url", "careers.privacy_policy_url"),
            ConsentTextVersion = reader.ReadString(careers, "consent_text_version", "careers.consent_text_version"),
        };

    private static Optional<int?> Retention(JsonFieldReader reader, JsonElement body)
    {
        var section = reader.ReadStructure(body, "retention");
        return section.Value is { ValueKind: JsonValueKind.Object } retention ? reader.ReadInt(retention, "default_months", "retention.default_months") : default;
    }

    private static Optional<IReadOnlyList<PipelineStageInput>?> Stages(JsonFieldReader reader, JsonElement body)
    {
        var section = reader.ReadStructure(body, "pipeline");
        if (section.Value is not { ValueKind: JsonValueKind.Object } pipeline)
        {
            return default;
        }

        var list = reader.ReadArray(pipeline, "stages", "pipeline.stages");
        if (!list.HasValue || list.Value is not { } items)
        {
            return default;
        }

        var stages = new List<PipelineStageInput>();
        for (var index = 0; index < items.Count; index++)
        {
            var prefix = $"pipeline.stages.{index.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
            var item = items[index];
            stages.Add(new PipelineStageInput
            {
                Stage = reader.ReadString(item, "stage", $"{prefix}.stage"),
                Enabled = reader.ReadBoolean(item, "enabled", $"{prefix}.enabled"),
                AutoEmail = reader.ReadBoolean(item, "auto_email", $"{prefix}.auto_email"),
                Labels = reader.ReadStringMap(item, "labels"),
            });
        }

        return new Optional<IReadOnlyList<PipelineStageInput>?>(stages);
    }
}
