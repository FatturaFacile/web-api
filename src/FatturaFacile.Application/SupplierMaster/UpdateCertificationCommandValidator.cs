// <copyright file="UpdateCertificationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of a certificate change.</summary>
public sealed class UpdateCertificationCommandValidator : AbstractValidator<UpdateCertificationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCertificationCommandValidator"/> class.</summary>
    public UpdateCertificationCommandValidator()
    {
        _ = RuleFor(c => c.Input).SetValidator(new CertificationInputValidator()).OverridePropertyName(string.Empty);
    }
}
