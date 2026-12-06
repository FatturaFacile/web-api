// <copyright file="GenerateAccrualReversalsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Generates the reversal entries of the posted accrual closing entries (Laravel "AccrualController@generateReversals").
/// </summary>
public sealed record GenerateAccrualReversalsCommand : ICommand<AccrualReversalsDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the fiscal year whose accruals are reversed; the year of the code, or the current one, when empty.
    /// </summary>
    public Guid? FiscalYearId { get; init; }

    /// <summary>
    /// Gets the year code to look the fiscal year up by.
    /// </summary>
    public int? Year { get; init; }

    /// <summary>
    /// Gets the accruals to reverse; every accrual of the fiscal year when empty.
    /// </summary>
    public IReadOnlyList<Guid>? AccrualIds { get; init; }

    /// <summary>
    /// Gets the date of the reversal entries; the reversal date of each accrual when empty.
    /// </summary>
    public DateOnly? ReversalDate { get; init; }
}
