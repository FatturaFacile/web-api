// <copyright file="AdjustTimeBankCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>A manual correction of the time bank: signed minutes and a mandatory reason.</summary>
public sealed record AdjustTimeBankCommand : ICommand<TimeBankEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the user (the employee of the working time records).</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the signed minutes, never zero.</summary>
    public Optional<int?> Minutes { get; init; }

    /// <summary>Gets the effective day; today when it is not sent.</summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
