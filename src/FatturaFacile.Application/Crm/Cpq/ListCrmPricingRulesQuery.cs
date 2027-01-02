// <copyright file="ListCrmPricingRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Lists the pricing rules by priority, or reads one.</summary>
/// <param name="Id">The rule to read.</param>
public sealed record ListCrmPricingRulesQuery(Guid? Id = null) : IQuery<IReadOnlyList<CrmPricingRuleDto>>;
