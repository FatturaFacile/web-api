// <copyright file="PayrollShortTimeCaseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A short-time work case with its claims, as returned to clients.</summary>
public sealed record PayrollShortTimeCaseDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company, none for a shared row.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the kind.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the department concerned, none for the whole company.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the cause of the loss of work.</summary>
    public string Cause { get; init; } = string.Empty;

    /// <summary>Gets the day the authorities were notified.</summary>
    public DateOnly? NotifiedOn { get; init; }

    /// <summary>Gets a value indicating whether the case is urgent.</summary>
    public bool IsUrgent { get; init; }

    /// <summary>Gets the first day of the short-time work.</summary>
    public DateOnly StartsOn { get; init; }

    /// <summary>Gets the last day of the short-time work.</summary>
    public DateOnly? EndsOn { get; init; }

    /// <summary>Gets the reference the authorities gave to the case.</summary>
    public string? AuthorityReference { get; init; }

    /// <summary>Gets the claims of the case, without their lines.</summary>
    public IReadOnlyList<PayrollShortTimeClaimDto> Claims { get; init; } = [];

    /// <summary>Gets the moment the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the moment the row was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by every company.</summary>
    public bool IsGeneric { get; init; }
}
