// <copyright file="GetSurveyVoiceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The voice note of an answer.
/// </summary>
/// <param name="Id">The answer.</param>
public sealed record GetSurveyVoiceQuery(Guid Id) : IRequest<SurveyVoiceFile>;
