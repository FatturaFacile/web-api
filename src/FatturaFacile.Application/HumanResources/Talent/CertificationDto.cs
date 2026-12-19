// <copyright file="CertificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>A certification held by an employee.</summary>
public sealed record CertificationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the course that grants it.</summary>
    public Guid? CourseId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the number of the certificate.</summary>
    public string? CertificateNumber { get; init; }

    /// <summary>Gets the issuing authority.</summary>
    public string IssuingAuthority { get; init; } = string.Empty;

    /// <summary>Gets the day it was issued.</summary>
    public DateOnly? IssueDate { get; init; }

    /// <summary>Gets the day it expires.</summary>
    public DateOnly? ExpiryDate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether it is mandatory.</summary>
    public bool IsMandatory { get; init; }

    /// <summary>Gets the instant the renewal alert was sent.</summary>
    public DateTime? RenewalAlertSentAt { get; init; }
}
