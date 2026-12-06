// <copyright file="BillDeliveryNoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Validates <see cref="BillDeliveryNoteCommand"/>: the overrides.
/// </summary>
public sealed class BillDeliveryNoteCommandValidator : AbstractValidator<BillDeliveryNoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BillDeliveryNoteCommandValidator"/> class.
    /// </summary>
    public BillDeliveryNoteCommandValidator()
    {
        this.AddOverrideRules(c => c.Overrides);
    }
}
