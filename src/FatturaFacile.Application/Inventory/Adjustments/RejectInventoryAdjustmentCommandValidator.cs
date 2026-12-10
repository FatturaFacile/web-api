// <copyright file="RejectInventoryAdjustmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// Validates <see cref="RejectInventoryAdjustmentCommand"/> (the legacy "WorkflowActionRequest").
/// </summary>
public sealed class RejectInventoryAdjustmentCommandValidator : AbstractValidator<RejectInventoryAdjustmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectInventoryAdjustmentCommandValidator"/> class.
    /// </summary>
    public RejectInventoryAdjustmentCommandValidator()
    {
        this.MaxLength(c => c.Reason.Value, "reason", 1000);
        this.MaxLength(c => c.Notes.Value, "notes", InventoryAdjustmentLimits.NotesMaxLength);
    }
}
