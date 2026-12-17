// <copyright file="PortfolioFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Portfolio;

/// <summary>The filters of the portfolio overview.</summary>
public sealed record PortfolioFilter
{
    /// <summary>Gets one status or a comma separated list.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the type.</summary>
    public string? ProjectType { get; init; }

    /// <summary>Gets the sector.</summary>
    public string? SectorType { get; init; }

    /// <summary>Gets the billing method.</summary>
    public string? BillingMethod { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the project manager.</summary>
    public Guid? ProjectManagerUserId { get; init; }

    /// <summary>Gets the portfolio.</summary>
    public Guid? PortfolioId { get; init; }

    /// <summary>Gets the health.</summary>
    public string? HealthStatus { get; init; }

    /// <summary>Gets a value indicating whether only projects with a CUP or CIG are wanted.</summary>
    public bool HasPublicCodes { get; init; }

    /// <summary>Gets the text in number, name, CUP or CIG.</summary>
    public string? Search { get; init; }

    /// <summary>Gets the earliest planned end.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the latest planned start.</summary>
    public DateOnly? To { get; init; }
}
