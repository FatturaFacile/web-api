// <copyright file="UnbilledSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>What a project has billed and what it still has to bill.</summary>
public sealed record UnbilledSummaryDto
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the billing model, when the project has a contract.</summary>
    public string? BillingModel { get; init; }

    /// <summary>Gets the value of the contract.</summary>
    public decimal ContractValue { get; init; }

    /// <summary>Gets the net amount of the issued invoices, less the credit notes.</summary>
    public decimal BilledToDate { get; init; }

    /// <summary>Gets the net amount of the invoices not issued yet.</summary>
    public decimal DraftBilling { get; init; }

    /// <summary>Gets the value of the hours and costs waiting for invoicing.</summary>
    public decimal UnbilledTimeAndMaterials { get; init; }

    /// <summary>Gets the completed milestones waiting for invoicing.</summary>
    public int UnbilledMilestones { get; init; }

    /// <summary>Gets the SAL certificates still open.</summary>
    public int OpenSalCertificates { get; init; }

    /// <summary>Gets the invoice amount of the open SAL certificates.</summary>
    public decimal OpenSalInvoiceAmount { get; init; }

    /// <summary>Gets the guarantee retention, when the project has a contract.</summary>
    public RetentionBalanceDto? Retention { get; init; }

    /// <summary>Gets the latest valuation of the work in progress.</summary>
    public LatestWipDto? LatestWipRun { get; init; }
}
