// <copyright file="ListCrmEngagementRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Lists the field and activity rules in order.</summary>
public sealed record ListCrmEngagementRulesQuery : IQuery<IReadOnlyList<CrmEngagementRuleDto>>;
