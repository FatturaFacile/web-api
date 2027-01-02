// <copyright file="ListCrmConsentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Consents;

/// <summary>Reads the consents of a contact or lead.</summary>
/// <param name="ContactId">The contact.</param>
/// <param name="LeadId">The lead.</param>
public sealed record ListCrmConsentsQuery(Guid? ContactId, Guid? LeadId) : IQuery<CrmConsentsDto>;
