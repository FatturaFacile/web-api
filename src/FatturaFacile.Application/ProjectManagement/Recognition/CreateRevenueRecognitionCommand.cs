// <copyright file="CreateRevenueRecognitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Recognition;

/// <summary>Recognises the revenue of a project for an accounting date and books the period adjustments to the ledger.</summary>
public sealed record CreateRevenueRecognitionCommand : ICommand<RevenueRecognitionDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the accounting date.</summary>
    public Optional<DateOnly?> AccountingPeriodDate { get; init; }

    /// <summary>Gets the completion percentage stated by a manager (percentage of completion only).</summary>
    public Optional<decimal?> OverrideCompletionPercentage { get; init; }
}
