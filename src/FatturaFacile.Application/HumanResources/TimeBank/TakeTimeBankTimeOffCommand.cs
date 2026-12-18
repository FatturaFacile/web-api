// <copyright file="TakeTimeBankTimeOffCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Time off taken against the time bank; refused when the balance does not cover it.</summary>
public sealed record TakeTimeBankTimeOffCommand : ICommand<TimeBankEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the user (the employee of the working time records).</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the day of the time off.</summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>Gets the minutes taken.</summary>
    public Optional<int?> Minutes { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
