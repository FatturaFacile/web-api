// <copyright file="CrmDuplicateMergeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>A resolved duplicate.</summary>
/// <param name="Id">The candidate.</param>
/// <param name="Status">The state.</param>
/// <param name="SurvivorLead">The lead kept.</param>
/// <param name="MergedLeadId">The lead merged into it.</param>
public sealed record CrmDuplicateMergeDto(Guid Id, string Status, CrmLeadDto SurvivorLead, Guid MergedLeadId);
