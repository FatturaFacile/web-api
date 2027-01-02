// <copyright file="GetPublicSurveyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The survey behind a public link.
/// </summary>
/// <param name="Token">The token.</param>
public sealed record GetPublicSurveyQuery(string Token) : IRequest<PublicSurveyDto>;
