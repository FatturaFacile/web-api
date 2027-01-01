// <copyright file="CrmPartyLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>A decision taken when an account was linked to a contact.</summary>
public sealed class CrmPartyLinkDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the account id.</summary>
    public Guid AccountId { get; set; }

    /// <summary>Gets or sets the outcome.</summary>
    public string Outcome { get; set; } = string.Empty;

    /// <summary>Gets or sets the matched on.</summary>
    public string? MatchedOn { get; set; }

    /// <summary>Gets or sets the contact id.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the candidate contact ids.</summary>
    public IReadOnlyList<Guid> CandidateContactIds { get; set; } = [];

    /// <summary>Gets or sets the note.</summary>
    public string? Note { get; set; }

    /// <summary>Gets or sets the updated at.</summary>
    public DateTime? UpdatedAt { get; set; }
}
