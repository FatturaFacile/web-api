// <copyright file="CrmRoutingResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>The outcome of routing a lead.</summary>
/// <param name="AssignedUserId">The representative chosen.</param>
/// <param name="RuleId">The rule applied.</param>
/// <param name="DefaultRule">Whether the default rule was applied.</param>
public sealed record CrmRoutingResult(Guid? AssignedUserId, Guid? RuleId, bool DefaultRule);
