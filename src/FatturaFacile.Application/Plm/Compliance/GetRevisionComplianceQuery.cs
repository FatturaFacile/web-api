// <copyright file="GetRevisionComplianceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Compliance;

/// <summary>Evaluates the compliance of a revision.</summary>
/// <param name="Id">The revision.</param>
/// <param name="Strategy">The strategy code.</param>
public sealed record GetRevisionComplianceQuery(Guid Id, string? Strategy) : IQuery<ComplianceEvaluationDto>;
