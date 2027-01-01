// <copyright file="CrmIntakeLead.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>A lead read from a delivery.</summary>
/// <param name="Lead">The lead, not yet stored.</param>
/// <param name="ExternalId">The identifier given by the sender.</param>
/// <param name="EventType">The behaviour announced with the lead.</param>
public sealed record CrmIntakeLead(CrmLead Lead, string? ExternalId, string? EventType);
