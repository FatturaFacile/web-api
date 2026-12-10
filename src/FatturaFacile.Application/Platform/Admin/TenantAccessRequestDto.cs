// <copyright file="TenantAccessRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// A request of a user to join a company, as shown to the platform administrators.
/// </summary>
public sealed class TenantAccessRequestDto
{
    /// <summary>
    /// Gets the identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the status ("pending", "approved" or "rejected").
    /// </summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// Gets the requested company name.
    /// </summary>
    public string RequestedCompanyName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the requested tax identifier.
    /// </summary>
    public string RequestedTaxId { get; init; } = string.Empty;

    /// <summary>
    /// Gets the requested country.
    /// </summary>
    public string RequestedCountry { get; init; } = string.Empty;

    /// <summary>
    /// Gets the company the requester joined, once decided.
    /// </summary>
    public TenantAccessRequestTenantDto? Tenant { get; init; }

    /// <summary>
    /// Gets the requester.
    /// </summary>
    public TenantAccessRequestUserDto? User { get; init; }

    /// <summary>
    /// Gets the platform administrator who decided the request.
    /// </summary>
    public Guid? DecidedBy { get; init; }

    /// <summary>
    /// Gets the decision instant (UTC).
    /// </summary>
    public DateTime? DecidedAt { get; init; }

    /// <summary>
    /// Gets the reason of the refusal.
    /// </summary>
    public string? RejectionReason { get; init; }

    /// <summary>
    /// Gets the creation instant (UTC).
    /// </summary>
    public DateTime? CreatedAt { get; init; }
}
