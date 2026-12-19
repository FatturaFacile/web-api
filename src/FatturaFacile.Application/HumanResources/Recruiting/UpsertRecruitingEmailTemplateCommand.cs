// <copyright file="UpsertRecruitingEmailTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Writes the e-mail sent when an application reaches a stage, in one locale.</summary>
public sealed record UpsertRecruitingEmailTemplateCommand : ICommand<RecruitingEmailTemplateDto>, ITransactionalRequest
{
    /// <summary>Gets the stage, as it appears in the route.</summary>
    public string Stage { get; init; } = string.Empty;

    /// <summary>Gets the locale, as it appears in the route.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets the subject.</summary>
    public Optional<string?> Subject { get; init; }

    /// <summary>Gets the body.</summary>
    public Optional<string?> Body { get; init; }

    /// <summary>Gets whether the e-mail is sent.</summary>
    public Optional<bool?> IsEnabled { get; init; }
}
