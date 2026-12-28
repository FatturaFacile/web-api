// <copyright file="SavePosTerminalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates <see cref="SavePosTerminalCommand"/>.</summary>
public sealed class SavePosTerminalCommandValidator : AbstractValidator<SavePosTerminalCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SavePosTerminalCommandValidator"/> class.</summary>
    public SavePosTerminalCommandValidator()
    {
        _ = When(c => c.Id is null, () =>
        {
            _ = RuleFor(c => c.TerminalCode).NotEmpty().OverridePropertyName("terminal_code");
            _ = RuleFor(c => c.Name).NotEmpty().OverridePropertyName("name");
            _ = RuleFor(c => c.WarehouseId).NotEmpty().OverridePropertyName("warehouse_id");
        });
        _ = RuleFor(c => c.TerminalCode).Must(v => v is null || v.Trim().Length > 0).MaximumLength(40).OverridePropertyName("terminal_code");
        _ = RuleFor(c => c.Name).Must(v => v is null || v.Trim().Length > 0).MaximumLength(160).OverridePropertyName("name");
        _ = RuleFor(c => c.Jurisdiction).Must(v => v is null || PosJurisdictions.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("jurisdiction");
        _ = RuleFor(c => c.Settings!.Rounding!.Mode).Must(v => v is null || string.Equals(v, "none", StringComparison.Ordinal) || string.Equals(v, "chf_005", StringComparison.Ordinal))
            .When(c => c.Settings?.Rounding is not null).OverridePropertyName("settings.rounding.mode");
        _ = RuleFor(c => c.Settings!.LoyaltyPointValue).GreaterThan(0m).LessThanOrEqualTo(1000m)
            .When(c => c.Settings?.LoyaltyPointValue is not null).OverridePropertyName("settings.loyalty_point_value");
        _ = RuleFor(c => c.Settings!.Shortcuts).Must(v => v!.Values.All(s => s is { Length: <= 24 }))
            .When(c => c.Settings?.Shortcuts is not null).OverridePropertyName("settings.shortcuts");
        _ = RuleFor(c => c.Settings!.CashDenominations).Must(v => v!.Count <= 40 && v.All(d => d > 0m))
            .When(c => c.Settings?.CashDenominations is not null).OverridePropertyName("settings.cash_denominations");
    }
}
