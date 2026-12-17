// <copyright file="GetInspectionPlanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Reads a plan with its characteristics.</summary>
/// <param name="Id">The plan.</param>
public sealed record GetInspectionPlanQuery(Guid Id) : IRequest<InspectionPlanDto>;
