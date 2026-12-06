// <copyright file="GetContactStatisticsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// Gets the receivables statistics of a contact ("GET /api/v1/crm/contacts/{id}/statistics").
/// </summary>
/// <param name="ContactId">The contact identifier.</param>
public sealed record GetContactStatisticsQuery(Guid ContactId) : IQuery<ContactStatisticsDto>;
