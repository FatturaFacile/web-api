// <copyright file="RecordExpenseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Records an out-of-pocket expense waiting for approval.</summary>
public sealed record RecordExpenseCommand : ICommand<CostEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the kind.</summary>
    public Optional<string?> ExpenseCategory { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the day.</summary>
    public Optional<DateOnly?> IncurredDate { get; init; }

    /// <summary>Gets the phase.</summary>
    public Optional<Guid?> PhaseId { get; init; }

    /// <summary>Gets the task.</summary>
    public Optional<Guid?> TaskId { get; init; }

    /// <summary>Gets the receipt.</summary>
    public Optional<Guid?> ReceiptDocumentId { get; init; }

    /// <summary>Gets a value indicating whether it is billable.</summary>
    public Optional<bool?> IsBillable { get; init; }
}
