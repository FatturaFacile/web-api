// <copyright file="SaveTimeBankSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>The cap and the credit lifetime of the time bank of an employee; a null limit removes it.</summary>
public sealed record SaveTimeBankSettingsCommand : ICommand<TimeBankBalanceDto>, ITransactionalRequest
{
    /// <summary>Gets the user (the employee of the working time records).</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the most minutes the bank can hold.</summary>
    public Optional<int?> CapMinutes { get; init; }

    /// <summary>Gets the months a credit stays usable.</summary>
    public Optional<int?> ExpiryMonths { get; init; }
}
