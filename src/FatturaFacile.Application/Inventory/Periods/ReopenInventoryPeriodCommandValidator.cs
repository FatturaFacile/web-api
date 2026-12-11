// <copyright file="ReopenInventoryPeriodCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Validates <see cref="ReopenInventoryPeriodCommand"/>.
/// </summary>
public sealed class ReopenInventoryPeriodCommandValidator : AbstractValidator<ReopenInventoryPeriodCommand>
{
    /// <summary>
    /// The minimum length of the reason.
    /// </summary>
    public const int ReasonMinLength = 5;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReopenInventoryPeriodCommandValidator"/> class.
    /// </summary>
    public ReopenInventoryPeriodCommandValidator()
    {
        this.Required(c => c.Reason.Value, "reason");
        _ = RuleFor(c => c.Reason.Value)
            .Must(v => v is null || v.Length >= ReasonMinLength)
            .WithMessage($"The reason field must be at least {ReasonMinLength} characters.")
            .OverridePropertyName("reason");
        this.MaxLength(c => c.Reason.Value, "reason", InventoryPeriodClosing.ReasonMaxLength);
    }
}
