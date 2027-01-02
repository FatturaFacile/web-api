// <copyright file="CrmLeadDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>A lead.</summary>
public sealed class CrmLeadDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the first name.</summary>
    public string? FirstName { get; set; }

    /// <summary>Gets or sets the last name.</summary>
    public string? LastName { get; set; }

    /// <summary>Gets or sets the full name.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Gets or sets the company name.</summary>
    public string? CompanyName { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the email.</summary>
    public string? Email { get; set; }

    /// <summary>Gets or sets the phone.</summary>
    public string? Phone { get; set; }

    /// <summary>Gets or sets the phone in E.164 form.</summary>
    public string? PhoneE164 { get; set; }

    /// <summary>Gets or sets the lead this one was merged into.</summary>
    public Guid? MergedIntoLeadId { get; set; }

    /// <summary>Gets or sets the website.</summary>
    public string? Website { get; set; }

    /// <summary>Gets or sets the country.</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the disqualification reason.</summary>
    public string? DisqualificationReason { get; set; }

    /// <summary>Gets or sets the score.</summary>
    public int Score { get; set; }

    /// <summary>Gets or sets the rating.</summary>
    public string Rating { get; set; } = string.Empty;

    /// <summary>Gets or sets the rating label.</summary>
    public string? RatingLabel { get; set; }

    /// <summary>Gets or sets the score breakdown.</summary>
    public IReadOnlyList<object> ScoreBreakdown { get; set; } = [];

    /// <summary>Gets or sets the score model.</summary>
    public string? ScoreModel { get; set; }

    /// <summary>Gets or sets the score calculated at.</summary>
    public DateTime? ScoreCalculatedAt { get; set; }

    /// <summary>Gets or sets the scored at.</summary>
    public DateTime? ScoredAt { get; set; }

    /// <summary>Gets or sets the assigned user id.</summary>
    public Guid? AssignedUserId { get; set; }

    /// <summary>Gets or sets the assigned at.</summary>
    public DateTime? AssignedAt { get; set; }

    /// <summary>Gets or sets the duplicate of id.</summary>
    public Guid? DuplicateOfId { get; set; }

    /// <summary>Gets or sets the vat number.</summary>
    public string? VatNumber { get; set; }

    /// <summary>Gets or sets the industry.</summary>
    public string? Industry { get; set; }

    /// <summary>Gets or sets the region.</summary>
    public string? Region { get; set; }

    /// <summary>Gets or sets the state region.</summary>
    public string? StateRegion { get; set; }

    /// <summary>Gets or sets the product line.</summary>
    public string? ProductLine { get; set; }

    /// <summary>Gets or sets the company size.</summary>
    public int? CompanySize { get; set; }

    /// <summary>Gets or sets the employee count.</summary>
    public int? EmployeeCount { get; set; }

    /// <summary>Gets or sets the estimated revenue.</summary>
    public decimal? EstimatedRevenue { get; set; }

    /// <summary>Gets or sets the annual revenue estimate.</summary>
    public decimal? AnnualRevenueEstimate { get; set; }

    /// <summary>Gets or sets the estimated budget.</summary>
    public decimal? EstimatedBudget { get; set; }

    /// <summary>Gets or sets the last activity at.</summary>
    public DateTime? LastActivityAt { get; set; }

    /// <summary>Gets or sets the email opens.</summary>
    public int EmailOpens { get; set; }

    /// <summary>Gets or sets the catalog downloads.</summary>
    public int CatalogDownloads { get; set; }

    /// <summary>Gets or sets the site visits.</summary>
    public int SiteVisits { get; set; }

    /// <summary>Gets or sets the campaign that brought the lead.</summary>
    public Guid? CampaignId { get; set; }

    /// <summary>Gets or sets the lead source.</summary>
    public CrmLeadSourceDto? LeadSource { get; set; }

    /// <summary>Gets or sets the converted at.</summary>
    public DateTime? ConvertedAt { get; set; }

    /// <summary>Gets or sets the converted account id.</summary>
    public Guid? ConvertedAccountId { get; set; }

    /// <summary>Gets or sets the converted contact id.</summary>
    public Guid? ConvertedContactId { get; set; }

    /// <summary>Gets or sets the converted opportunity id.</summary>
    public Guid? ConvertedOpportunityId { get; set; }

    /// <summary>Gets or sets the tags.</summary>
    public IReadOnlyList<string>? Tags { get; set; }

    /// <summary>Gets or sets the created at.</summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>Gets or sets the updated at.</summary>
    public DateTime? UpdatedAt { get; set; }
}
