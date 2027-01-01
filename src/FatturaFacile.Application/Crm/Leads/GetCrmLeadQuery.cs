// <copyright file="GetCrmLeadQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Reads a lead.</summary>
/// <param name="Id">The id.</param>
public sealed record GetCrmLeadQuery(Guid Id) : IQuery<CrmLeadDto>;
