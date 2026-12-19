// <copyright file="PayrollCollectiveAgreementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A collective labour agreement as returned to clients.</summary>
public sealed record PayrollCollectiveAgreementDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company, none for a shared row.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the weekly hours with two decimals.</summary>
    public string WeeklyHours { get; init; } = "0.00";

    /// <summary>Gets the number of monthly installments.</summary>
    public int Installments { get; init; }

    /// <summary>Gets the month of the fourteenth installment.</summary>
    public int FourteenthMonth { get; init; }

    /// <summary>Gets the employer social security rate in percent with two decimals.</summary>
    public string? EmployerInpsRatePercent { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the moment the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the moment the row was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by every company.</summary>
    public bool IsGeneric { get; init; }

    /// <summary>Gets the levels, when they are loaded.</summary>
    public IReadOnlyList<PayrollCollectiveAgreementLevelDto>? Levels { get; init; }
}
