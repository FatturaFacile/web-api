// <copyright file="SaveCrmLeadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Creates or updates a lead.</summary>
public sealed record SaveCrmLeadCommand : ICommand<CrmLeadDto>, ITransactionalRequest
{
    /// <summary>Gets the id.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the first name.</summary>
    public Optional<string?> FirstName { get; init; }

    /// <summary>Gets the last name.</summary>
    public Optional<string?> LastName { get; init; }

    /// <summary>Gets the company name.</summary>
    public Optional<string?> CompanyName { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the email.</summary>
    public Optional<string?> Email { get; init; }

    /// <summary>Gets the phone.</summary>
    public Optional<string?> Phone { get; init; }

    /// <summary>Gets the website.</summary>
    public Optional<string?> Website { get; init; }

    /// <summary>Gets the country.</summary>
    public Optional<string?> Country { get; init; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the lead source code.</summary>
    public Optional<string?> LeadSourceCode { get; init; }

    /// <summary>Gets the campaign id.</summary>
    public Optional<Guid?> CampaignId { get; init; }

    /// <summary>Gets the assigned user id.</summary>
    public Optional<Guid?> AssignedUserId { get; init; }

    /// <summary>Gets the estimated budget.</summary>
    public Optional<decimal?> EstimatedBudget { get; init; }

    /// <summary>Gets the tags.</summary>
    public Optional<List<string>?> Tags { get; init; }

    /// <summary>Gets the vat number.</summary>
    public Optional<string?> VatNumber { get; init; }

    /// <summary>Gets the industry.</summary>
    public Optional<string?> Industry { get; init; }

    /// <summary>Gets the region.</summary>
    public Optional<string?> Region { get; init; }

    /// <summary>Gets the product line.</summary>
    public Optional<string?> ProductLine { get; init; }

    /// <summary>Gets the company size.</summary>
    public Optional<int?> CompanySize { get; init; }

    /// <summary>Gets the estimated revenue.</summary>
    public Optional<decimal?> EstimatedRevenue { get; init; }
}
