// <copyright file="CrmDuplicatesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Either the candidates to review, or the records matching or sharing identifiers.</summary>
public sealed class CrmDuplicatesDto
{
    /// <summary>Gets or sets the page of candidates.</summary>
    public GridPagedResult<CrmDuplicateCandidateDto>? Candidates { get; set; }

    /// <summary>Gets or sets the entity searched: "contacts" or "leads".</summary>
    public string Entity { get; set; } = "contacts";

    /// <summary>Gets or sets "matches" or "groups".</summary>
    public string Mode { get; set; } = "groups";

    /// <summary>Gets or sets the groups.</summary>
    public IReadOnlyList<CrmDuplicateGroupDto> Groups { get; set; } = [];
}
