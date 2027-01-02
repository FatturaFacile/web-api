// <copyright file="ListCrmQuoteConfigurationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Lists the quotes, latest first, or reads one.</summary>
/// <param name="Id">The quote to read.</param>
/// <param name="Status">The status filter.</param>
/// <param name="OpportunityId">The opportunity filter.</param>
public sealed record ListCrmQuoteConfigurationsQuery(Guid? Id = null, string? Status = null, Guid? OpportunityId = null) : IQuery<IReadOnlyList<CrmQuoteConfigurationDto>>;
