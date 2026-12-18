// <copyright file="SaveTimeDailyRecordCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Creates or corrects the working time of a day; correcting an existing day needs a reason.</summary>
public sealed record SaveTimeDailyRecordCommand : ICommand<DailyTimeRecordDto>, ITransactionalRequest
{
    /// <summary>Gets the user, or null for the current user.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the local day.</summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>Gets the worked minutes.</summary>
    public Optional<int?> WorkedMinutes { get; init; }

    /// <summary>Gets the start, in local time or with an offset.</summary>
    public Optional<string?> StartTime { get; init; }

    /// <summary>Gets the end, in local time or with an offset.</summary>
    public Optional<string?> EndTime { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }

    /// <summary>Gets the work location.</summary>
    public Optional<string?> WorkLocation { get; init; }

    /// <summary>Gets the note on the work location.</summary>
    public Optional<string?> WorkLocationNote { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
