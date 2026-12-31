// <copyright file="VerifyCertificationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of a verification.</summary>
public sealed class VerifyCertificationCommandValidator : AbstractValidator<VerifyCertificationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="VerifyCertificationCommandValidator"/> class.</summary>
    public VerifyCertificationCommandValidator()
    {
        _ = RuleFor(c => c.Status).NotEmpty().Must(s => SupplierMasterRules.VerificationStatuses.Contains(s, StringComparer.Ordinal)).OverridePropertyName("status");
    }
}
