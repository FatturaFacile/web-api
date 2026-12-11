// <copyright file="ReleaseStockLotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Validates <see cref="ReleaseStockLotCommand"/>: an optional reason.
/// </summary>
public sealed class ReleaseStockLotCommandValidator : AbstractValidator<ReleaseStockLotCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReleaseStockLotCommandValidator"/> class.
    /// </summary>
    public ReleaseStockLotCommandValidator()
    {
        this.MaxLength(c => c.Reason.Value, "reason", StockLotRules.BlockReasonMaxLength);
    }
}
