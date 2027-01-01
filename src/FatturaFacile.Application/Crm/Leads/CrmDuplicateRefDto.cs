// <copyright file="CrmDuplicateRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>The record a lead looks like.</summary>
/// <param name="Type">"lead", "contact" or "account".</param>
/// <param name="Id">The record.</param>
/// <param name="Summary">A readable label.</param>
public sealed record CrmDuplicateRefDto(string Type, Guid Id, string? Summary);
