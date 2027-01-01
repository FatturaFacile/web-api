// <copyright file="ValidateIdentifierQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of the identifier check.</summary>
public sealed class ValidateIdentifierQueryValidator : AbstractValidator<ValidateIdentifierQuery>
{
    private static readonly string[] Types = ["uid", "iban", "partita_iva", "codice_fiscale", "sdi_code"];

    /// <summary>Initializes a new instance of the <see cref="ValidateIdentifierQueryValidator"/> class.</summary>
    public ValidateIdentifierQueryValidator()
    {
        _ = RuleFor(q => q.Type).NotEmpty().Must(t => Types.Contains(t, StringComparer.Ordinal)).OverridePropertyName("type");
        _ = RuleFor(q => q.Value).NotEmpty().MaximumLength(60).OverridePropertyName("value");
    }
}
