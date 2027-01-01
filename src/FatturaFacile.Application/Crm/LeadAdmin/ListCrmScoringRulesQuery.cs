// <copyright file="ListCrmScoringRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Lists the demographic and behavioral rules, or reads one.</summary>
/// <param name="Id">The rule, or null for all.</param>
public sealed record ListCrmScoringRulesQuery(Guid? Id = null) : IQuery<IReadOnlyList<CrmScoringRuleDto>>;
