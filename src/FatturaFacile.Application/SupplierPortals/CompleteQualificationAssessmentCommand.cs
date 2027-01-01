// <copyright file="CompleteQualificationAssessmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Completes an assessment.</summary>
/// <param name="Id">The assessment.</param>
public sealed record CompleteQualificationAssessmentCommand(Guid Id) : IRequest<QualificationAssessmentDto>;
