// <copyright file="GetContactHierarchyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// Gets the ancestors and the descendant tree of a contact ("GET /api/v1/crm/contacts/{id}/hierarchy").
/// </summary>
/// <param name="ContactId">The contact identifier.</param>
public sealed record GetContactHierarchyQuery(Guid ContactId) : IQuery<ContactHierarchyDto>;
