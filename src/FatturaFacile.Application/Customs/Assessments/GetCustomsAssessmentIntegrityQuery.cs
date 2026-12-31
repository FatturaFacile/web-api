// <copyright file="GetCustomsAssessmentIntegrityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Checks the archived files of a decision.</summary>
/// <param name="Id">The decision.</param>
public sealed record GetCustomsAssessmentIntegrityQuery(Guid Id) : IRequest<CustomsIntegrityDto>;
