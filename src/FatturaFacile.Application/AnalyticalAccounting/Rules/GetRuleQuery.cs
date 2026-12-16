// <copyright file="GetRuleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>Gets one derivation rule.</summary>
/// <param name="Id">The rule.</param>
public sealed record GetRuleQuery(Guid Id) : IQuery<DerivationRuleDto>;
