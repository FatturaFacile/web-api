// <copyright file="CertificationInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of the certificate fields.</summary>
public sealed class CertificationInputValidator : AbstractValidator<CertificationInput>
{
    /// <summary>Initializes a new instance of the <see cref="CertificationInputValidator"/> class.</summary>
    public CertificationInputValidator()
    {
        _ = RuleFor(i => i.DocumentType).MaximumLength(50).Matches("^[a-z0-9_]+$", RegexOptions.ExplicitCapture).When(i => i.DocumentType is not null).OverridePropertyName("document_type");
        _ = RuleFor(i => i.CertificateNumber).MaximumLength(100).OverridePropertyName("certificate_number");
        _ = RuleFor(i => i.IssuingAuthority).MaximumLength(150).OverridePropertyName("issuing_authority");
        _ = RuleFor(i => i.CountryCode).Length(2).When(i => !string.IsNullOrEmpty(i.CountryCode)).OverridePropertyName("country_code");
        _ = RuleFor(i => i.ExpiresAt).GreaterThanOrEqualTo(i => i.IssuedAt).When(i => i.ExpiresAt is not null && i.IssuedAt is not null).OverridePropertyName("expires_at");
        _ = RuleFor(i => i.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
