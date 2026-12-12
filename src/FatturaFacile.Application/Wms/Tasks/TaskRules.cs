// <copyright file="TaskRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// The shape rules of a task body (Laravel "TaskRequest::rules").
/// </summary>
public static class TaskRules
{
    /// <summary>The highest priority.</summary>
    public const int MaxPriority = 100;

    /// <summary>The highest planned quantity.</summary>
    public const decimal MaxQuantity = 9_999_999_999m;

    /// <summary>Checks the fields shared by create and update.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The body.</param>
    /// <param name="quantityPresence">Whether the planned quantity must be sent.</param>
    public static void Check(ICollection<ValidationFailure> failures, ITaskBody body, Presence quantityPresence)
    {
        ArgumentNullException.ThrowIfNull(body);
        Common.WmsRules.WholeNumberRange(failures, "priority", body.Priority, Presence.Optional, (0, MaxPriority));
        ContractRules.Amount(failures, "planned_quantity", body.PlannedQuantity, quantityPresence, min: 0m, max: MaxQuantity, minExclusive: true);
        ContractRules.Text(failures, "reference", body.Reference, Presence.Optional, WmsTask.ReferenceMaxLength);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, WmsTask.NotesMaxLength);
    }
}
