// <copyright file="AdvanceRepairOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Validates <see cref="AdvanceRepairOrderCommand"/>.
/// </summary>
public sealed class AdvanceRepairOrderCommandValidator : AbstractValidator<AdvanceRepairOrderCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AdvanceRepairOrderCommandValidator"/> class.
    /// </summary>
    public AdvanceRepairOrderCommandValidator()
    {
        this.Required(c => c.Status.Value, "status");
        this.OneOf(c => c.Status.Value, "status", RepairOrder.TargetStatuses);
        this.MaxLength(c => c.Diagnosis.Value, "diagnosis", RepairOrder.TextMaxLength);
        this.MaxLength(c => c.Resolution.Value, "resolution", RepairOrder.TextMaxLength);
        this.Between(c => c.LabourAmount.Value, "labour_amount", min: 0m, max: null);
        _ = RuleFor(c => c.LabourAmount.Value)
            .Must(v => v is null || decimal.Round(v.Value, 2, MidpointRounding.AwayFromZero) == v.Value)
            .WithMessage("The labour amount field must have 0-2 decimal places.")
            .OverridePropertyName("labour_amount");
    }
}
