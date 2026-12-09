// <copyright file="DeleteRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Deletes a commission rule with its tiers.
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteRuleCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
