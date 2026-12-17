// <copyright file="PflProjectFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>The fields of a portfolio project as sent by the client.</summary>
public abstract record PflProjectFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> ProjectCode { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the type.</summary>
    public Optional<string?> ProjectType { get; init; }

    /// <summary>Gets the billing model.</summary>
    public Optional<string?> BillingModel { get; init; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the CUP code.</summary>
    public Optional<string?> CupCode { get; init; }

    /// <summary>Gets the CIG code.</summary>
    public Optional<string?> CigCode { get; init; }

    /// <summary>Gets the contract number.</summary>
    public Optional<string?> ContractNumber { get; init; }

    /// <summary>Gets the convention code.</summary>
    public Optional<string?> ConventionCode { get; init; }

    /// <summary>Gets the FatturaPA reference block.</summary>
    public Optional<string?> PaDocumentType { get; init; }

    /// <summary>Gets the start.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the end.</summary>
    public Optional<DateOnly?> TargetEndDate { get; init; }

    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the project manager.</summary>
    public Optional<Guid?> ProjectManagerId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the legal entity.</summary>
    public Optional<Guid?> LegalEntityId { get; init; }

    /// <summary>Gets whether it is a template.</summary>
    public Optional<bool?> IsTemplate { get; init; }

    /// <summary>Gets the template name.</summary>
    public Optional<string?> TemplateName { get; init; }
}
