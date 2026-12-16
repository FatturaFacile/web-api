// <copyright file="CreateRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>Creates a derivation rule.</summary>
public sealed record CreateRuleCommand : RuleFields, ICommand<DerivationRuleDto>, ITransactionalRequest;
