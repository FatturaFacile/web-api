// <copyright file="CrmScorePreviewLead.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>The values of a hypothetical lead.</summary>
public sealed class CrmScorePreviewLead
{
    /// <summary>Gets or sets the company.</summary>
    public string? CompanyName { get; set; }

    /// <summary>Gets or sets the job title.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the email.</summary>
    public string? Email { get; set; }

    /// <summary>Gets or sets the phone.</summary>
    public string? Phone { get; set; }

    /// <summary>Gets or sets the website.</summary>
    public string? Website { get; set; }

    /// <summary>Gets or sets the country.</summary>
    public string? Country { get; set; }

    /// <summary>Gets or sets the region.</summary>
    public string? StateRegion { get; set; }

    /// <summary>Gets or sets the industry.</summary>
    public string? Industry { get; set; }

    /// <summary>Gets or sets the product line.</summary>
    public string? ProductLine { get; set; }

    /// <summary>Gets or sets the VAT number.</summary>
    public string? VatNumber { get; set; }

    /// <summary>Gets or sets the employees.</summary>
    public int? EmployeeCount { get; set; }

    /// <summary>Gets or sets the yearly revenue.</summary>
    public decimal? AnnualRevenueEstimate { get; set; }

    /// <summary>Gets or sets the budget.</summary>
    public decimal? EstimatedBudget { get; set; }
}
