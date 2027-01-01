// <copyright file="StartQualificationAssessmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Opens a draft assessment.</summary>
/// <param name="Input">The data.</param>
public sealed record StartQualificationAssessmentCommand(QualificationAssessmentInput Input) : IRequest<QualificationAssessmentDto>;
