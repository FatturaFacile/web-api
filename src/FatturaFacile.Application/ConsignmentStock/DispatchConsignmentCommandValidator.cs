// <copyright file="DispatchConsignmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Validates <see cref="DispatchConsignmentCommand"/>.
/// </summary>
public sealed class DispatchConsignmentCommandValidator : AbstractValidator<DispatchConsignmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DispatchConsignmentCommandValidator"/> class.
    /// </summary>
    public DispatchConsignmentCommandValidator()
    {
        _ = RuleFor(c => c.Dispatch.Lines).NotEmpty().OverridePropertyName("lines");
        _ = RuleFor(c => c.Dispatch.SupplierDdtNumber).MaximumLength(60).OverridePropertyName("supplier_ddt_number");
        _ = RuleFor(c => c.Dispatch.Notes).MaximumLength(2000).OverridePropertyName("notes");
        _ = RuleForEach(c => c.Dispatch.Lines).SetValidator(new DispatchLineValidator()).OverridePropertyName("lines");
    }
}
