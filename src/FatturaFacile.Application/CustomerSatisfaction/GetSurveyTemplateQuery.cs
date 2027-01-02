// <copyright file="GetSurveyTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// One survey rule.
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record GetSurveyTemplateQuery(Guid Id) : IRequest<SurveyTemplateDto>;
