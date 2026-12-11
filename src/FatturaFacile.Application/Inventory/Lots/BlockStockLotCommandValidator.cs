// <copyright file="BlockStockLotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Validates <see cref="BlockStockLotCommand"/> (the legacy "PrecautionaryBlockRequest"): a reason of 3 to 1000 characters and
/// the "quarantine" or "blocked" status.
/// </summary>
public sealed class BlockStockLotCommandValidator : AbstractValidator<BlockStockLotCommand>
{
    /// <summary>
    /// The minimum length of the reason.
    /// </summary>
    public const int ReasonMinLength = 3;

    /// <summary>
    /// Initializes a new instance of the <see cref="BlockStockLotCommandValidator"/> class.
    /// </summary>
    public BlockStockLotCommandValidator()
    {
        this.Required(c => c.Reason.Value, "reason");
        _ = RuleFor(c => c.Reason.Value)
            .Must(v => v is null || v.Length >= ReasonMinLength)
            .WithMessage($"The reason field must be at least {ReasonMinLength} characters.")
            .OverridePropertyName("reason");
        this.MaxLength(c => c.Reason.Value, "reason", StockLotRules.BlockReasonMaxLength);
        this.OneOf(c => c.ComplianceStatus.Value, "compliance_status", StockLot.BlockStatuses);
    }
}
