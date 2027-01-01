// <copyright file="AddCertificationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of a new certificate.</summary>
public sealed class AddCertificationCommandValidator : AbstractValidator<AddCertificationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddCertificationCommandValidator"/> class.</summary>
    public AddCertificationCommandValidator()
    {
        _ = RuleFor(c => c.Input.DocumentType).NotEmpty().OverridePropertyName("document_type");
        _ = RuleFor(c => c.Input).SetValidator(new CertificationInputValidator()).OverridePropertyName(string.Empty);
    }
}
