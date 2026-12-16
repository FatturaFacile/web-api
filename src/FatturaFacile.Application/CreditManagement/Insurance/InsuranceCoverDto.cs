// <copyright file="InsuranceCoverDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>The cover the insurer grants on a customer under a policy.</summary>
public sealed record InsuranceCoverDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the policy.</summary>
    public Guid PolicyId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the amount of receivables insured on the customer.</summary>
    public decimal InsuredLimit { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the day the cover was granted.</summary>
    public DateOnly? GrantedOn { get; init; }

    /// <summary>Gets the last day of the cover.</summary>
    public DateOnly? ExpiresOn { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the time of the last change.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }
}
