// <copyright file="UpdateSerialWarrantyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Validates <see cref="UpdateSerialWarrantyCommand"/>.
/// </summary>
public sealed class UpdateSerialWarrantyCommandValidator : AbstractValidator<UpdateSerialWarrantyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateSerialWarrantyCommandValidator"/> class.
    /// </summary>
    public UpdateSerialWarrantyCommandValidator()
    {
        this.BetweenInt(c => c.WarrantyMonths.Value, "warranty_months", 1, StockSerialRules.MaxWarrantyMonths);
        this.MaxLength(c => c.WarrantyTerms.Value, "warranty_terms", StockSerialRules.TextMaxLength);
        this.MaxLength(c => c.Notes.Value, "notes", StockSerialRules.TextMaxLength);
    }
}
