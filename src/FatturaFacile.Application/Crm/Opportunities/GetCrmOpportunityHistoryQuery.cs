// <copyright file="GetCrmOpportunityHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Reads the stage history of a deal.</summary>
/// <param name="Id">The id.</param>
public sealed record GetCrmOpportunityHistoryQuery(Guid Id) : IQuery<IReadOnlyList<CrmStageHistoryDto>>;
