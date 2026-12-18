// <copyright file="CreateStaffingNeedCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Sets how many people a department needs on a shift type on weekdays, weekends or holidays.</summary>
public sealed record CreateStaffingNeedCommand : ICommand<StaffingNeedDto>, ITransactionalRequest
{
    /// <summary>Gets the department.</summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>Gets the shift type.</summary>
    public Optional<Guid?> ShiftTypeId { get; init; }

    /// <summary>Gets the kind of day (see <see cref="Domain.HumanResources.StaffingDayKinds"/>).</summary>
    public Optional<string?> DayKind { get; init; }

    /// <summary>Gets the people needed.</summary>
    public Optional<int?> RequiredCount { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day of validity; null for no end.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }
}
