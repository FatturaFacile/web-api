// <copyright file="ListCrmLeadEventsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Lists the behaviour of a lead, newest first.</summary>
/// <param name="Id">The lead.</param>
public sealed record ListCrmLeadEventsQuery(Guid Id) : IQuery<IReadOnlyList<CrmLeadEventDto>>;
