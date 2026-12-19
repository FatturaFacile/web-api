// <copyright file="PayrollSalaryCertificateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A Swiss salary certificate of an employee, as returned to clients.</summary>
public sealed record PayrollSalaryCertificateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company, none for a shared row.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the first day of the employment in the year.</summary>
    public DateOnly PeriodFrom { get; init; }

    /// <summary>Gets the last day of the employment in the year.</summary>
    public DateOnly PeriodTo { get; init; }

    /// <summary>Gets box 1, the salary.</summary>
    public string Box1Salary { get; init; } = "0.00";

    /// <summary>Gets box 2, the fringe benefits.</summary>
    public string Box2Benefits { get; init; } = "0.00";

    /// <summary>Gets box 3, the irregular payments.</summary>
    public string Box3Irregular { get; init; } = "0.00";

    /// <summary>Gets box 4, the capital payments.</summary>
    public string Box4Capital { get; init; } = "0.00";

    /// <summary>Gets box 7, the other payments.</summary>
    public string Box7Other { get; init; } = "0.00";

    /// <summary>Gets box 8, the gross total.</summary>
    public string Box8Gross { get; init; } = "0.00";

    /// <summary>Gets box 9, the social contributions.</summary>
    public string Box9SocialContributions { get; init; } = "0.00";

    /// <summary>Gets box 10, the pension fund contributions.</summary>
    public string Box10Pension { get; init; } = "0.00";

    /// <summary>Gets box 11, the net total.</summary>
    public string Box11Net { get; init; } = "0.00";

    /// <summary>Gets box 12, the withholding tax.</summary>
    public string Box12WithholdingTax { get; init; } = "0.00";

    /// <summary>Gets box 13, the expense reimbursements.</summary>
    public string Box13Expenses { get; init; } = "0.00";

    /// <summary>Gets the remarks.</summary>
    public string? Remarks { get; init; }

    /// <summary>Gets when the certificate was generated.</summary>
    public DateTime GeneratedAt { get; init; }

    /// <summary>Gets the moment the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the moment the row was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by every company.</summary>
    public bool IsGeneric { get; init; }
}
