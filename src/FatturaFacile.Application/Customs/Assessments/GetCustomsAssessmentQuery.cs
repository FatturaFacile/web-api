// <copyright file="GetCustomsAssessmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Shows a decision.</summary>
/// <param name="Id">The decision.</param>
public sealed record GetCustomsAssessmentQuery(Guid Id) : IRequest<CustomsAssessmentDecisionDto>;
