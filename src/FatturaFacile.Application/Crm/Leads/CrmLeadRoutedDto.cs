// <copyright file="CrmLeadRoutedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>A routed lead.</summary>
/// <param name="Lead">The lead.</param>
/// <param name="Routing">The outcome.</param>
public sealed record CrmLeadRoutedDto(CrmLeadDto Lead, CrmRoutingResult Routing);
