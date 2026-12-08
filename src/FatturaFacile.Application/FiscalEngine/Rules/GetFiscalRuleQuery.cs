// <copyright file="GetFiscalRuleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// Gets one rule.
/// </summary>
/// <param name="Id">The identifier.</param>
public sealed record GetFiscalRuleQuery(Guid Id) : IQuery<FiscalRuleDto>;
