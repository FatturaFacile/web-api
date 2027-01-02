// <copyright file="GetSurveyDispatchQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// One invitation.
/// </summary>
/// <param name="Id">The invitation.</param>
public sealed record GetSurveyDispatchQuery(Guid Id) : IRequest<SurveyDispatchDto>;
