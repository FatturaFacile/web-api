// <copyright file="CreateConditionRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Creates a condition rule.</summary>
public sealed record CreateConditionRuleCommand : ConditionRuleFields, ICommand<ConditionRuleDto>, ITransactionalRequest;
