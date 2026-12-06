// <copyright file="PeriodCloseTaskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// A task of the close checklist of a fiscal period as the API returns it (Laravel "PeriodCloseController::task").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="FiscalPeriodId">The fiscal period.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="IsBlocking">Whether the task stops the closing of the period.</param>
/// <param name="Status">The status.</param>
/// <param name="CreatedBy">The user who added the task.</param>
/// <param name="CompletedBy">The user who did or waived the task.</param>
/// <param name="CompletedAt">The instant the task was done or waived, ISO 8601.</param>
/// <param name="CompletionNote">The completion note.</param>
public sealed record PeriodCloseTaskDto(
    Guid Id,
    Guid FiscalPeriodId,
    string Title,
    string? Description,
    bool IsBlocking,
    string Status,
    Guid? CreatedBy,
    Guid? CompletedBy,
    string? CompletedAt,
    string? CompletionNote)
{
    /// <summary>
    /// Builds the DTO of a task.
    /// </summary>
    /// <param name="task">The task.</param>
    /// <returns>The DTO.</returns>
    public static PeriodCloseTaskDto From(PeriodCloseTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return new PeriodCloseTaskDto(
            task.Id,
            task.FiscalPeriodId,
            task.Title,
            task.Description,
            task.IsBlocking,
            task.Status,
            task.CreatedBy,
            task.CompletedBy,
            LedgerDateFormat.Instant(task.CompletedAt),
            task.CompletionNote);
    }
}
