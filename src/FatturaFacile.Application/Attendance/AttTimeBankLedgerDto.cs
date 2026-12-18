// <copyright file="AttTimeBankLedgerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The balances of the time bank of an employee.</summary>
public sealed record AttTimeBankLedgerDto
{
    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the flexitime balance.</summary>
    public int GleitzeitBalanceMinutes { get; init; }

    /// <summary>Gets the statutory overtime balance.</summary>
    public int UeberzeitArgBalanceMinutes { get; init; }

    /// <summary>Gets the year of the counters.</summary>
    public int YtdYear { get; init; }

    /// <summary>Gets the remote days.</summary>
    public int TeleworkDaysYtd { get; init; }

    /// <summary>Gets the days with worked time.</summary>
    public int TotalWorkingDaysYtd { get; init; }

    /// <summary>Gets the share of remote days.</summary>
    public double TeleworkPercentageYtd { get; init; }
}
