// <copyright file="RequestCorrectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Files a correction request for a missing or wrong punch; the log stays untouched until the personnel office approves.</summary>
public sealed record RequestCorrectionCommand : ICommand<AttCorrectionDto>, ITransactionalRequest
{
    /// <summary>Gets the person; the caller when missing.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the local day.</summary>
    public Optional<DateOnly?> WorkDate { get; init; }

    /// <summary>Gets the requested event, one of the punch kinds or the daily entry.</summary>
    public Optional<string?> RequestedEventType { get; init; }

    /// <summary>Gets the requested instant as typed by the employee, in local time unless it carries an offset.</summary>
    public Optional<string?> RequestedTimestamp { get; init; }

    /// <summary>Gets the requested duration of the day in minutes.</summary>
    public Optional<int?> RequestedDurationMinutes { get; init; }

    /// <summary>Gets the requested work mode.</summary>
    public Optional<string?> RequestedWorkMode { get; init; }

    /// <summary>Gets the reason code.</summary>
    public Optional<string?> ReasonCode { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
