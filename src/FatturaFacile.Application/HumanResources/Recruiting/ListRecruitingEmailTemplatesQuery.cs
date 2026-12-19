// <copyright file="ListRecruitingEmailTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Lists the e-mail templates of the pipeline stages: the ones the company wrote and the defaults for the rest.</summary>
/// <param name="Stage">The stage to list; an unknown stage lists all.</param>
/// <param name="Locale">The locale to list; an unknown locale lists all.</param>
public sealed record ListRecruitingEmailTemplatesQuery(string? Stage, string? Locale) : IRequest<IReadOnlyList<RecruitingEmailTemplateDto>>;
