// <copyright file="AddScheduleGroupMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Puts a user in a schedule group over a period.</summary>
public sealed record AddScheduleGroupMemberCommand : ICommand<ScheduleGroupMemberDto>, ITransactionalRequest
{
    /// <summary>Gets the group.</summary>
    public Guid GroupId { get; init; }

    /// <summary>Gets the user.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the first day of the membership.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day of the membership.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }
}
