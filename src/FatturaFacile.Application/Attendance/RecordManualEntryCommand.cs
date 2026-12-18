// <copyright file="RecordManualEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Enters a missed or wrong punch for an employee, with a mandatory reason.</summary>
public sealed record RecordManualEntryCommand : ICommand<AttManualEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the person the punch belongs to.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the punch kind.</summary>
    public Optional<string?> EventType { get; init; }

    /// <summary>Gets the instant as typed, in local time unless it carries an offset.</summary>
    public Optional<string?> OccurredAt { get; init; }

    /// <summary>Gets the work mode; the office when missing.</summary>
    public Optional<string?> WorkMode { get; init; }

    /// <summary>Gets the reason, kept in the history.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the address of the caller.</summary>
    public string? IpAddress { get; init; }
}
