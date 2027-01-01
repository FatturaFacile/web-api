// <copyright file="SaveSupplierProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of the master data form.</summary>
public sealed class SaveSupplierProfileCommandValidator : AbstractValidator<SaveSupplierProfileCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveSupplierProfileCommandValidator"/> class.</summary>
    public SaveSupplierProfileCommandValidator()
    {
        _ = RuleFor(c => c.Input).SetValidator(new SupplierProfileInputValidator()).OverridePropertyName(string.Empty);
    }
}
