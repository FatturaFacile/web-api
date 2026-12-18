// <copyright file="GenerateShiftsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Creates draft shifts from the sequences and the exceptions; it replaces the drafts of an earlier generation.</summary>
public sealed record GenerateShiftsCommand : ICommand<ShiftGenerationDto>, ITransactionalRequest
{
    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> From { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> To { get; init; }

    /// <summary>Gets the employees to plan; every employee with an assignment when it is not sent.</summary>
    public Optional<IReadOnlyList<Guid?>?> EmployeeIds { get; init; }
}
