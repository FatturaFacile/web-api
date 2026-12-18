// <copyright file="CloseTimePeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>
/// Closes the working time records of a month: clock events, daily records and time entries of the month can no longer be
/// created, corrected or deleted until the month is reopened.
/// </summary>
public sealed record CloseTimePeriodCommand : ICommand<TimeClosingDto>, ITransactionalRequest
{
    /// <summary>Gets the year.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the month (1 to 12).</summary>
    public Optional<int?> Month { get; init; }

    /// <summary>Gets a value indicating whether the working time is transferred to the payroll inputs while closing.</summary>
    public Optional<bool?> TransferToPayroll { get; init; }
}
