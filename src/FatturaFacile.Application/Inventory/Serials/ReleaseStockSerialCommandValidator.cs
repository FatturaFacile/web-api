// <copyright file="ReleaseStockSerialCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Lots;
using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Validates <see cref="ReleaseStockSerialCommand"/>: the reason is optional but bounded.
/// </summary>
public sealed class ReleaseStockSerialCommandValidator : AbstractValidator<ReleaseStockSerialCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReleaseStockSerialCommandValidator"/> class.
    /// </summary>
    public ReleaseStockSerialCommandValidator()
    {
        this.MaxLength(c => c.Reason.Value, "reason", StockLotRules.BlockReasonMaxLength);
    }
}
