// <copyright file="RpProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A skill profile of an employee.</summary>
public sealed record RpProfileDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the employee name.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the skill.</summary>
    public Guid SkillId { get; init; }

    /// <summary>Gets the skill name.</summary>
    public string? SkillName { get; init; }

    /// <summary>Gets the skill category.</summary>
    public string? Category { get; init; }

    /// <summary>Gets the level.</summary>
    public int ProficiencyLevel { get; init; }

    /// <summary>Gets the last valid day.</summary>
    public DateOnly? ValidUntilDate { get; init; }

    /// <summary>Gets a value indicating whether the profile is valid today.</summary>
    public bool IsValid { get; init; }

    /// <summary>Gets a value indicating whether the skill needs a certificate.</summary>
    public bool RequiresCertification { get; init; }

    /// <summary>Gets the certificate code.</summary>
    public string? CertificationCode { get; init; }

    /// <summary>Gets the certificate state: not_required, valid, missing or expired.</summary>
    public string CertificationStatus { get; init; } = RpCertificationStatuses.NotRequired;

    /// <summary>Gets the last day the certificate is valid.</summary>
    public DateOnly? CertificationValidUntil { get; init; }
}
