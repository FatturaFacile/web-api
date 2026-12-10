// <copyright file="RecordInventoryCountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Validates <see cref="RecordInventoryCountCommand"/>.
/// </summary>
public sealed class RecordInventoryCountCommandValidator : AbstractValidator<RecordInventoryCountCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordInventoryCountCommandValidator"/> class.
    /// </summary>
    /// <param name="lines">The count lines.</param>
    public RecordInventoryCountCommandValidator(IRepository<InventoryCountLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        this.Required(c => c.SessionLineId.Value, "session_line_id");
        this.Exists(c => c.SessionLineId.Value, "session_line_id", lines);
        this.Required(c => c.CountedQuantity.Value, "counted_quantity");
        this.Between(c => c.CountedQuantity.Value, "counted_quantity", min: 0m, max: null);
        this.MaxLength(c => c.DeviceId.Value, "device_id", InventoryCountEntry.DeviceMaxLength);
        this.MaxLength(c => c.Notes.Value, "notes", InventoryCountEntry.NotesMaxLength);
    }
}
