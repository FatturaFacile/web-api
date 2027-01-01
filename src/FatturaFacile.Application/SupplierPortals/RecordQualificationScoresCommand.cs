// <copyright file="RecordQualificationScoresCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Records scores of a draft assessment.</summary>
/// <param name="Id">The assessment.</param>
/// <param name="Input">The scores.</param>
public sealed record RecordQualificationScoresCommand(Guid Id, QualificationScoresInput Input) : IRequest<QualificationAssessmentDto>;
