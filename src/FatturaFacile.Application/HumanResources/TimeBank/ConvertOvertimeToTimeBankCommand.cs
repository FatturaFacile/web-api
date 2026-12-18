// <copyright file="ConvertOvertimeToTimeBankCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>
/// Converts the overtime of a month into time off credit. Only the overtime rules flagged for the time bank are converted, with
/// their credit percent; the cap of the employee limits the credit. Running it again books only the difference.
/// </summary>
public sealed record ConvertOvertimeToTimeBankCommand : ICommand<TimeBankConversionDto>, ITransactionalRequest
{
    /// <summary>Gets the user (the employee of the working time records).</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the month, as yyyy-MM.</summary>
    public Optional<string?> Month { get; init; }
}
