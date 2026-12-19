// <copyright file="JobOfferDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>A job offer letter and its signature state.</summary>
public sealed record JobOfferDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the application the offer belongs to.</summary>
    public Guid ApplicationId { get; init; }

    /// <summary>Gets the proposed yearly gross salary.</summary>
    public decimal ProposedSalary { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the day the candidate starts.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the employment type.</summary>
    public string EmploymentType { get; init; } = string.Empty;

    /// <summary>Gets the contract type.</summary>
    public string ContractType { get; init; } = string.Empty;

    /// <summary>Gets the weekly hours.</summary>
    public decimal WeeklyHours { get; init; }

    /// <summary>Gets the probation period in months.</summary>
    public int ProbationMonths { get; init; }

    /// <summary>Gets the last day the offer is valid.</summary>
    public DateOnly? ValidUntil { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the signature status.</summary>
    public string SignatureStatus { get; init; } = string.Empty;

    /// <summary>Gets the signature provider.</summary>
    public string SignatureProvider { get; init; } = string.Empty;

    /// <summary>Gets the identifier of the signature at the provider.</summary>
    public string? SignatureExternalId { get; init; }

    /// <summary>Gets the text of the letter.</summary>
    public string RenderedBody { get; init; } = string.Empty;

    /// <summary>Gets the instant the offer was sent.</summary>
    public DateTime? SentAt { get; init; }

    /// <summary>Gets the instant the offer was signed.</summary>
    public DateTime? SignedAt { get; init; }

    /// <summary>Gets the instant the offer was declined.</summary>
    public DateTime? DeclinedAt { get; init; }

    /// <summary>Gets the instant the offer was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
