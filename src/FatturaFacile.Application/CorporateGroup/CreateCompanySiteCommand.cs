// <copyright file="CreateCompanySiteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Creates a site of a company.</summary>
public sealed record CreateCompanySiteCommand : ICommand<CompanySiteDto>, ITransactionalRequest
{
    /// <summary>Gets the company.</summary>
    public Guid CompanyId { get; init; }

    /// <summary>Gets the code, unique among the sites of the company.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the type, "branch" by default.</summary>
    public string? SiteType { get; init; }

    /// <summary>Gets the street address.</summary>
    public string? AddressLine { get; init; }

    /// <summary>Gets the city.</summary>
    public string? City { get; init; }

    /// <summary>Gets the postal code.</summary>
    public string? PostalCode { get; init; }

    /// <summary>Gets the province.</summary>
    public string? Province { get; init; }

    /// <summary>Gets the country, "IT" by default.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the profit center.</summary>
    public Guid? ProfitCenterId { get; init; }
}
