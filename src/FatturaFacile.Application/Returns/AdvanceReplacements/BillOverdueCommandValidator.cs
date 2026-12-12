// <copyright file="BillOverdueCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Validates <see cref="BillOverdueCommand"/> (Laravel "AdvanceReplacementBillRequest"): the only field of the body is a boolean,
/// whose type the payload reader checks.
/// </summary>
public sealed class BillOverdueCommandValidator : AbstractValidator<BillOverdueCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BillOverdueCommandValidator"/> class.
    /// </summary>
    public BillOverdueCommandValidator()
    {
        _ = RuleFor(c => c.Id).NotEmpty();
    }
}
