// <copyright file="OpenTimeBankCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>The opening balance of an employee when the time bank starts; allowed once per employee.</summary>
public sealed record OpenTimeBankCommand : ICommand<TimeBankEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the user (the employee of the working time records).</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the signed minutes.</summary>
    public Optional<int?> Minutes { get; init; }

    /// <summary>Gets the day the balance counts from.</summary>
    public Optional<DateOnly?> AsOf { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
