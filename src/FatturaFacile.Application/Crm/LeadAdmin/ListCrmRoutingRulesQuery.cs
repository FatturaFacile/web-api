// <copyright file="ListCrmRoutingRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Lists the routing rules by priority, or reads one.</summary>
/// <param name="Id">The rule, or null for all.</param>
public sealed record ListCrmRoutingRulesQuery(Guid? Id = null) : IQuery<IReadOnlyList<CrmRoutingRuleDto>>;
