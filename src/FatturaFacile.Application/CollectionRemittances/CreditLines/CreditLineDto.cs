// <copyright file="CreditLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>A bank credit line.</summary>
public sealed record CreditLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the bank account.</summary>
    public Guid CompanyBankAccountId { get; init; }

    /// <summary>Gets the facility.</summary>
    public string FacilityType { get; init; } = string.Empty;

    /// <summary>Gets the granted limit.</summary>
    public decimal GrantedLimitAmount { get; init; }

    /// <summary>Gets the drawn amount.</summary>
    public decimal UtilizedAmount { get; init; }

    /// <summary>Gets the available amount.</summary>
    public decimal AvailableAmount { get; init; }

    /// <summary>Gets the used share of the limit.</summary>
    public decimal UtilizationPercentage { get; init; }

    /// <summary>Gets the traffic light.</summary>
    public string TrafficLight { get; init; } = string.Empty;

    /// <summary>Gets the yearly interest rate.</summary>
    public decimal InterestRatePercentage { get; init; }

    /// <summary>Gets the commission.</summary>
    public decimal CommissionFeeAmount { get; init; }

    /// <summary>Gets the advanced share.</summary>
    public decimal AdvancePercentage { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidTo { get; init; }

    /// <summary>Gets a value indicating whether the line is active.</summary>
    public bool IsActive { get; init; }
}
