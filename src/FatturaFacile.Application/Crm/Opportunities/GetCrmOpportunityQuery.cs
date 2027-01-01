// <copyright file="GetCrmOpportunityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Reads a deal with its lines.</summary>
/// <param name="Id">The id.</param>
public sealed record GetCrmOpportunityQuery(Guid Id) : IQuery<CrmOpportunityDto>;
