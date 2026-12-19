// <copyright file="JobOffer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The job offer letter sent to a candidate and its signature state.</summary>
public sealed class JobOffer : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the application the offer belongs to.</summary>
    public Guid ApplicationId { get; set; }

    /// <summary>Gets or sets the proposed yearly gross salary.</summary>
    public decimal ProposedSalary { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the day the candidate starts.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the employment type.</summary>
    public string EmploymentType { get; set; } = "full_time";

    /// <summary>Gets or sets the contract type.</summary>
    public string ContractType { get; set; } = "permanent";

    /// <summary>Gets or sets the weekly hours.</summary>
    public decimal WeeklyHours { get; set; }

    /// <summary>Gets or sets the probation period in months.</summary>
    public int ProbationMonths { get; set; }

    /// <summary>Gets or sets the last day the offer is valid.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <summary>Gets or sets the status (see <see cref="OfferStatuses"/>).</summary>
    public string Status { get; set; } = OfferStatuses.Draft;

    /// <summary>Gets or sets the signature status (see <see cref="SignatureStatuses"/>).</summary>
    public string SignatureStatus { get; set; } = SignatureStatuses.NotRequested;

    /// <summary>Gets or sets the signature provider.</summary>
    public string SignatureProvider { get; set; } = "manual";

    /// <summary>Gets or sets the identifier of the signature at the provider.</summary>
    public string? SignatureExternalId { get; set; }

    /// <summary>Gets or sets the text of the letter.</summary>
    public string? RenderedBody { get; set; }

    /// <summary>Gets or sets the language of the letter.</summary>
    public string Locale { get; set; } = RecruitingLocales.English;

    /// <summary>Gets or sets the instant the offer was sent.</summary>
    public DateTime? SentAt { get; set; }

    /// <summary>Gets or sets the instant the offer was signed.</summary>
    public DateTime? SignedAt { get; set; }

    /// <summary>Gets or sets the instant the offer was declined.</summary>
    public DateTime? DeclinedAt { get; set; }

    /// <summary>Gets or sets the note of the candidate who declined.</summary>
    public string? DeclineNote { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
