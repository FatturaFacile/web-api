// <copyright file="ListSurveyTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The survey rules of the company.
/// </summary>
/// <param name="Search">Part of the name or code.</param>
/// <param name="SurveyType">Instrument filter.</param>
/// <param name="TriggerEvent">Event filter.</param>
/// <param name="IsActive">Active filter.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListSurveyTemplatesQuery(string? Search, string? SurveyType, string? TriggerEvent, bool? IsActive, int Page, int PerPage)
    : IRequest<GridPagedResult<SurveyTemplateDto>>;
