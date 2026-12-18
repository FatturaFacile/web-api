// <copyright file="AdjustTimeBankCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Records a manual posting of the time bank.</summary>
public sealed record AdjustTimeBankCommand : ICommand<AttAdjustmentDto>, ITransactionalRequest
{
    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the balance, one of the buckets; the flexitime balance when missing.</summary>
    public Optional<string?> Bucket { get; init; }

    /// <summary>Gets the kind of posting; a manual adjustment when missing.</summary>
    public Optional<string?> Type { get; init; }

    /// <summary>Gets the minutes to post, negative to take time out.</summary>
    public Optional<int?> MinutesDelta { get; init; }

    /// <summary>Gets the day of the posting; today when missing.</summary>
    public Optional<DateOnly?> EntryDate { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the kind of the record the posting refers to.</summary>
    public Optional<string?> ReferenceType { get; init; }

    /// <summary>Gets the record the posting refers to.</summary>
    public Optional<Guid?> ReferenceId { get; init; }
}
