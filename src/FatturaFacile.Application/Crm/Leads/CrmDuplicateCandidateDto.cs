// <copyright file="CrmDuplicateCandidateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>A duplicate to review.</summary>
public sealed class CrmDuplicateCandidateDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the lead.</summary>
    public CrmLeadDto? Lead { get; set; }

    /// <summary>Gets or sets the record it looks like.</summary>
    public CrmDuplicateRefDto? Candidate { get; set; }

    /// <summary>Gets or sets what matched.</summary>
    public string MatchType { get; set; } = string.Empty;

    /// <summary>Gets or sets the confidence.</summary>
    public decimal Confidence { get; set; }

    /// <summary>Gets or sets the state.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets who decided.</summary>
    public Guid? ResolvedBy { get; set; }

    /// <summary>Gets or sets when it was decided.</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>Gets or sets when it was found.</summary>
    public DateTime? CreatedAt { get; set; }
}
