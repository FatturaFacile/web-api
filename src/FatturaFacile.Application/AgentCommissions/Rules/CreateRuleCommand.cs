// <copyright file="CreateRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Creates a commission rule with its tiers.
/// </summary>
public sealed record CreateRuleCommand : RuleFields, ICommand<RuleDto>, ITransactionalRequest;
