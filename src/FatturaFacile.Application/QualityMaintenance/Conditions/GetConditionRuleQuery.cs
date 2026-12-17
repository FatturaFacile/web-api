// <copyright file="GetConditionRuleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Reads one condition rule.</summary>
/// <param name="Id">The rule.</param>
public sealed record GetConditionRuleQuery(Guid Id) : IRequest<ConditionRuleDto>;
