// <copyright file="RecallLotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Lots;
using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Validates <see cref="RecallLotCommand"/>: the reason is at most 1000 characters long.
/// </summary>
public sealed class RecallLotCommandValidator : AbstractValidator<RecallLotCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecallLotCommandValidator"/> class.
    /// </summary>
    public RecallLotCommandValidator()
    {
        this.MaxLength(c => c.Reason.Value, "reason", StockLotRules.BlockReasonMaxLength);
    }
}
