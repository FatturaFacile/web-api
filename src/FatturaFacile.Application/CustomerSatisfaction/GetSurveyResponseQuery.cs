// <copyright file="GetSurveyResponseQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// One answer.
/// </summary>
/// <param name="Id">The answer.</param>
public sealed record GetSurveyResponseQuery(Guid Id) : IRequest<SurveyResponseDto>;
