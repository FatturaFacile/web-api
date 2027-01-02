// <copyright file="GetSurveyLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The codes, scales and team members the screens need.
/// </summary>
public sealed record GetSurveyLookupsQuery : IRequest<SurveyLookupsDto>;
