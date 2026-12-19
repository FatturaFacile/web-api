// <copyright file="HrRecruitingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Recruiting;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the request bodies of the recruiting settings.</summary>
public static class HrRecruitingPayload
{
    /// <summary>Reads the body of <see cref="UpsertRecruitingEmailTemplateCommand"/>.</summary>
    /// <param name="stage">The stage, from the route.</param>
    /// <param name="locale">The locale, from the route.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpsertRecruitingEmailTemplateCommand> TemplateAsync(string stage, string locale, JsonElement body, IValidator<UpsertRecruitingEmailTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpsertRecruitingEmailTemplateCommand
        {
            Stage = stage,
            Locale = locale,
            Subject = reader.ReadString(body, "subject"),
            Body = reader.ReadString(body, "body"),
            IsEnabled = reader.ReadBoolean(body, "is_enabled"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
