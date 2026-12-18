// <copyright file="CreateScheduleGroupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Creates a schedule group.</summary>
public sealed record CreateScheduleGroupCommand : ICommand<ScheduleGroupDto>, ITransactionalRequest
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the active flag.</summary>
    public Optional<bool?> IsActive { get; init; }
}
