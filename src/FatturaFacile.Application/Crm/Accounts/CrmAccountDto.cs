// <copyright file="CrmAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>A CRM account.</summary>
public sealed class CrmAccountDto
{
    /// <summary>Gets or sets the sales territory.</summary>
    public Guid? TerritoryId { get; set; }

    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the account number.</summary>
    public string AccountNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the contact id.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the contact.</summary>
    public CrmAccountContactDto? Contact { get; set; }

    /// <summary>Gets or sets the parent account id.</summary>
    public Guid? ParentAccountId { get; set; }

    /// <summary>Gets or sets the owner user id.</summary>
    public Guid? OwnerUserId { get; set; }

    /// <summary>Gets or sets the industry.</summary>
    public string? Industry { get; set; }

    /// <summary>Gets or sets the tier.</summary>
    public string Tier { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the annual revenue.</summary>
    [FixedScaleDecimal(2)]
    public decimal? AnnualRevenue { get; set; }

    /// <summary>Gets or sets the employee count.</summary>
    public int? EmployeeCount { get; set; }

    /// <summary>Gets or sets the website.</summary>
    public string? Website { get; set; }

    /// <summary>Gets or sets the customer health index.</summary>
    public decimal CustomerHealthIndex { get; set; }

    /// <summary>Gets or sets the churn risk.</summary>
    public string ChurnRisk { get; set; } = string.Empty;

    /// <summary>Gets or sets the lifecycle stage.</summary>
    public string LifecycleStage { get; set; } = string.Empty;

    /// <summary>Gets or sets the last activity at.</summary>
    public DateTime? LastActivityAt { get; set; }

    /// <summary>Gets or sets the tags.</summary>
    public IReadOnlyList<string>? Tags { get; set; }

    /// <summary>Gets or sets the created at.</summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>Gets or sets the updated at.</summary>
    public DateTime? UpdatedAt { get; set; }
}
