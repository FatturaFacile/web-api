// <copyright file="UpdateWorkingCalendarCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Changes a working calendar.</summary>
public sealed record UpdateWorkingCalendarCommand : WorkingCalendarFields, ICommand<WorkingCalendarDto>, ITransactionalRequest
{
    /// <summary>Gets the calendar.</summary>
    public Guid Id { get; init; }
}
