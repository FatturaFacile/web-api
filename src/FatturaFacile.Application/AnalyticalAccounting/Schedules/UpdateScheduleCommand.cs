// <copyright file="UpdateScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>Changes a step-down schedule; its steps are replaced by the ones sent.</summary>
public sealed record UpdateScheduleCommand : ScheduleFields, ICommand<ScheduleDto>, ITransactionalRequest
{
    /// <summary>Gets the schedule.</summary>
    public Guid Id { get; init; }
}
