// <copyright file="ExplainCrmLeadScoreQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Explains the score of a lead.</summary>
/// <param name="Id">The lead.</param>
public sealed record ExplainCrmLeadScoreQuery(Guid Id) : IQuery<CrmScoreExplanationDto>;
