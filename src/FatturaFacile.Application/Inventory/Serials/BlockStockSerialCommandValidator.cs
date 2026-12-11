// <copyright file="BlockStockSerialCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Lots;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Validates <see cref="BlockStockSerialCommand"/> (the legacy "PrecautionaryBlockRequest"): a reason of 3 to 1000 characters and the
/// "quarantine" or "blocked" status.
/// </summary>
public sealed class BlockStockSerialCommandValidator : AbstractValidator<BlockStockSerialCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BlockStockSerialCommandValidator"/> class.
    /// </summary>
    public BlockStockSerialCommandValidator()
    {
        this.Required(c => c.Reason.Value, "reason");
        _ = RuleFor(c => c.Reason.Value)
            .Must(v => v is null || v.Length >= BlockStockLotCommandValidator.ReasonMinLength)
            .WithMessage($"The reason field must be at least {BlockStockLotCommandValidator.ReasonMinLength} characters.")
            .OverridePropertyName("reason");
        this.MaxLength(c => c.Reason.Value, "reason", StockLotRules.BlockReasonMaxLength);
        this.OneOf(c => c.ComplianceStatus.Value, "compliance_status", StockLot.BlockStatuses);
    }
}
