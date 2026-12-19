// <copyright file="TrainingRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>The enrollment of an employee in a training course.</summary>
public sealed record TrainingRecordDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the enrollment number.</summary>
    public string EnrollmentNumber { get; init; } = string.Empty;

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the course.</summary>
    public Guid CourseId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the day the course was assigned.</summary>
    public DateOnly AssignedDate { get; init; }

    /// <summary>Gets the day the course is scheduled.</summary>
    public DateOnly? ScheduledDate { get; init; }

    /// <summary>Gets the day the course was completed.</summary>
    public DateOnly? CompletedDate { get; init; }

    /// <summary>Gets the score.</summary>
    public decimal? Score { get; init; }

    /// <summary>Gets the cost.</summary>
    public decimal CostAmount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether the certificate was issued.</summary>
    public bool CertificateIssued { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
