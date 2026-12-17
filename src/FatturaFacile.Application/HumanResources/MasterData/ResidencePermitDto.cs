// <copyright file="ResidencePermitDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>The view of a residence permit.</summary>
public sealed record ResidencePermitDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the kind of permit.</summary>
    public string PermitType { get; init; } = string.Empty;

    /// <summary>Gets the permit number.</summary>
    public string? PermitNumber { get; init; }

    /// <summary>Gets the day of issue.</summary>
    public DateOnly? IssuedOn { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ExpiresOn { get; init; }

    /// <summary>Gets a value indicating whether the renewal was requested.</summary>
    public bool RenewalRequested { get; init; }

    /// <summary>Gets the day the renewal was requested.</summary>
    public DateOnly? RenewalRequestedOn { get; init; }

    /// <summary>Gets a value indicating whether the permit has expired today.</summary>
    public bool IsExpired { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
