// <copyright file="GetQualificationAssessmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>One assessment.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetQualificationAssessmentQuery(Guid Id) : IRequest<QualificationAssessmentDto>;
