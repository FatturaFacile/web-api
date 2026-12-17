// <copyright file="DeleteConditionRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Deletes a condition rule; its readings are kept.</summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteConditionRuleCommand(Guid Id) : IRequest<Unit>;
