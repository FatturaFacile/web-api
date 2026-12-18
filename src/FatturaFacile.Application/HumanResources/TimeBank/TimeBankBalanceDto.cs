// <copyright file="TimeBankBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>The balance of the time bank of an employee.</summary>
public sealed record TimeBankBalanceDto
{
    /// <summary>Gets the employee (the user of the working time records).</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the balance in minutes: the ledger minus the credits that have expired and are not yet consumed.</summary>
    public int BalanceMinutes { get; init; }

    /// <summary>Gets the sum of the lines of the ledger, in minutes.</summary>
    public int LedgerMinutes { get; init; }

    /// <summary>Gets the minutes of credit that lapsed unused.</summary>
    public int ExpiredMinutes { get; init; }

    /// <summary>Gets the credits that are about to expire, the soonest first.</summary>
    public IReadOnlyList<TimeBankExpiringDto> Expiring { get; init; } = [];

    /// <summary>Gets the most minutes the bank can hold; none means no cap.</summary>
    public int? CapMinutes { get; init; }

    /// <summary>Gets the months a credit stays usable; none means it never expires.</summary>
    public int? ExpiryMonths { get; init; }
}
