// <copyright file="SaveQualificationCriterionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Adds or changes a criterion.</summary>
/// <param name="Id">The criterion, or none to add one.</param>
/// <param name="Input">The data.</param>
public sealed record SaveQualificationCriterionCommand(Guid? Id, QualificationCriterionInput Input) : IRequest<QualificationCriterionDto>;
