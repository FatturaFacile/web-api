// <copyright file="ApproveInventoryAdjustmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// Validates <see cref="ApproveInventoryAdjustmentCommand"/> (the legacy "WorkflowActionRequest").
/// </summary>
public sealed class ApproveInventoryAdjustmentCommandValidator : AbstractValidator<ApproveInventoryAdjustmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveInventoryAdjustmentCommandValidator"/> class.
    /// </summary>
    public ApproveInventoryAdjustmentCommandValidator()
    {
        this.MaxLength(c => c.Reason.Value, "reason", 1000);
        this.MaxLength(c => c.Notes.Value, "notes", InventoryAdjustmentLimits.NotesMaxLength);
    }
}
