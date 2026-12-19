// <copyright file="PayrollEmployeeChildFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The fields of the body that creates or changes the child of an employee; the values that are not sent stay as they are.</summary>
public abstract record PayrollEmployeeChildFields
{
    /// <summary>Gets the longest name.</summary>
    public const int MaximumNameLength = 100;

    /// <summary>Gets the employee.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the first name.</summary>
    public Optional<string?> FirstName { get; init; }

    /// <summary>Gets the last name.</summary>
    public Optional<string?> LastName { get; init; }

    /// <summary>Gets the date of birth.</summary>
    public Optional<DateOnly?> DateOfBirth { get; init; }

    /// <summary>Gets a value indicating whether the child is in education.</summary>
    public Optional<bool?> InEducation { get; init; }

    /// <summary>Gets the day the education ends.</summary>
    public Optional<DateOnly?> EducationEndDate { get; init; }

    /// <summary>Gets a value indicating whether the child counts for the allowances.</summary>
    public Optional<bool?> AllowanceEligible { get; init; }
}
