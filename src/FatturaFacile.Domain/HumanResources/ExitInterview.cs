// <copyright file="ExitInterview.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The interview held with an employee who leaves; one per employee.</summary>
public sealed class ExitInterview : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee who leaves.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the offboarding checklist the interview belongs to.</summary>
    public Guid? OnboardingChecklistId { get; set; }

    /// <summary>Gets or sets the employee who held the interview.</summary>
    public Guid? InterviewerEmployeeId { get; set; }

    /// <summary>Gets or sets the day the interview was held.</summary>
    public DateOnly ConductedOn { get; set; }

    /// <summary>Gets or sets the reason for leaving (see <see cref="ExitReasonCodes"/>).</summary>
    public string ReasonCode { get; set; } = ExitReasonCodes.Other;

    /// <summary>Gets or sets whether the employee would recommend the company.</summary>
    public bool? WouldRecommend { get; set; }

    /// <summary>Gets or sets whether the employee may be hired again.</summary>
    public bool? EligibleForRehire { get; set; }

    /// <summary>Gets or sets the satisfaction rating, from 1 to 5.</summary>
    public int? SatisfactionRating { get; set; }

    /// <summary>Gets or sets the feedback, protected before it is stored.</summary>
    public string? Feedback { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
