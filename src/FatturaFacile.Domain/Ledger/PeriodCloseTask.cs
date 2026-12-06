// <copyright file="PeriodCloseTask.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A task of the close checklist of a fiscal period written by the users (table "gl_period_close_tasks", Laravel
/// "Modules\GeneralLedger\Models\PeriodCloseTask"): bank reconciliation signed off, inventory count booked. A blocking task must
/// be done or waived before the period can be closed.
/// </summary>
/// <param name="fiscalPeriodId">The fiscal period.</param>
/// <param name="title">The title.</param>
/// <param name="description">The description, if any.</param>
/// <param name="isBlocking">Whether the task stops the closing of the period until it is done or waived.</param>
public sealed class PeriodCloseTask(Guid fiscalPeriodId, string title, string? description, bool isBlocking) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the fiscal period.
    /// </summary>
    public Guid FiscalPeriodId { get; } = fiscalPeriodId;

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string Title { get; } = CatalogText.Required(title, FiscalCalendarRules.TaskTitleMaxLength, nameof(title));

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; } = CatalogText.Optional(description, FiscalCalendarRules.TaskDescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets a value indicating whether the task stops the closing of the period.
    /// </summary>
    public bool IsBlocking { get; } = isBlocking;

    /// <summary>
    /// Gets the status, see <see cref="PeriodCloseTaskStatuses"/>.
    /// </summary>
    public string Status { get; private set; } = PeriodCloseTaskStatuses.Open;

    /// <summary>
    /// Gets the user who did or waived the task.
    /// </summary>
    public Guid? CompletedBy { get; private set; }

    /// <summary>
    /// Gets the instant the task was done or waived.
    /// </summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// Gets the completion note (the reason of a waiver).
    /// </summary>
    public string? CompletionNote { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the task is blocking and still open.
    /// </summary>
    public bool IsOpenBlocking => IsBlocking && string.Equals(Status, PeriodCloseTaskStatuses.Open, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Marks the task done, waived or open again; who did it and when are recorded, and cleared when the task is open again.
    /// </summary>
    /// <param name="status">The new status.</param>
    /// <param name="note">The completion note.</param>
    /// <param name="by">The user who changes the status.</param>
    /// <param name="at">The instant of the change.</param>
    /// <exception cref="ArgumentException">The status is not one of <see cref="PeriodCloseTaskStatuses"/>.</exception>
    public void SetStatus(string status, string? note, Guid by, DateTime at)
    {
        if (!PeriodCloseTaskStatuses.IsValid(status))
        {
            throw new ArgumentException("The task status does not exist.", nameof(status));
        }

        var reopened = string.Equals(status, PeriodCloseTaskStatuses.Open, StringComparison.Ordinal);
        CompletionNote = CatalogText.Optional(note, FiscalCalendarRules.TaskNoteMaxLength, nameof(note));
        Status = status;
        CompletedBy = reopened ? null : by;
        CompletedAt = reopened ? null : at;
    }
}
