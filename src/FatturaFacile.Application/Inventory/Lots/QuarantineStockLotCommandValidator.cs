// <copyright file="QuarantineStockLotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Validates <see cref="QuarantineStockLotCommand"/>: an optional reason and the "quarantine" or "blocked" status.
/// </summary>
public sealed class QuarantineStockLotCommandValidator : AbstractValidator<QuarantineStockLotCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="QuarantineStockLotCommandValidator"/> class.
    /// </summary>
    public QuarantineStockLotCommandValidator()
    {
        this.MaxLength(c => c.Reason.Value, "reason", StockLotRules.BlockReasonMaxLength);
        this.OneOf(c => c.ComplianceStatus.Value, "compliance_status", StockLot.BlockStatuses);
    }
}
