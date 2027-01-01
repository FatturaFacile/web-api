// <copyright file="CrmLeadEventResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>A recorded event.</summary>
/// <param name="Event">The event.</param>
/// <param name="Created">Whether it is new, not a repeated delivery.</param>
public sealed record CrmLeadEventResultDto(CrmLeadEventDto Event, bool Created);
