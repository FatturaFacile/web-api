// <copyright file="QuarantineStockSerialCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Lots;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Validates <see cref="QuarantineStockSerialCommand"/>: the reason and the status are optional but bounded.
/// </summary>
public sealed class QuarantineStockSerialCommandValidator : AbstractValidator<QuarantineStockSerialCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="QuarantineStockSerialCommandValidator"/> class.
    /// </summary>
    public QuarantineStockSerialCommandValidator()
    {
        this.MaxLength(c => c.Reason.Value, "reason", StockLotRules.BlockReasonMaxLength);
        this.OneOf(c => c.ComplianceStatus.Value, "compliance_status", StockLot.BlockStatuses);
    }
}
