// <copyright file="RecordSimplifiedDayCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Records the total duration of a day (simplified recording, art. 73b OLL 1, and the waiver, art. 73a).</summary>
public sealed record RecordSimplifiedDayCommand : ICommand<DailyTimeRecordDto>, ITransactionalRequest
{
    /// <summary>Gets the day.</summary>
    public Optional<DateOnly?> WorkDate { get; init; }

    /// <summary>Gets the duration in minutes.</summary>
    public Optional<int?> DurationMinutes { get; init; }

    /// <summary>Gets the work mode.</summary>
    public Optional<string?> WorkMode { get; init; }

    /// <summary>Gets the channel.</summary>
    public Optional<string?> Channel { get; init; }
}
