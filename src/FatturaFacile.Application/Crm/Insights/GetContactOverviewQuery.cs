// <copyright file="GetContactOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// Gets the customer overview of a contact ("GET /api/v1/crm/contacts/{id}/overview").
/// </summary>
/// <param name="ContactId">The contact identifier.</param>
/// <param name="Group">Whether the figures cover the contact and all its descendants.</param>
public sealed record GetContactOverviewQuery(Guid ContactId, bool Group = false) : IQuery<ContactOverviewDto>;
