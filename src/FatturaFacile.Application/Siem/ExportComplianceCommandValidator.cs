// <copyright file="ExportComplianceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Siem;

/// <summary>Validates <see cref="ExportComplianceCommand"/>.</summary>
public sealed class ExportComplianceCommandValidator : AbstractValidator<ExportComplianceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ExportComplianceCommandValidator"/> class.</summary>
    public ExportComplianceCommandValidator()
    {
        this.RangeRules(r => r.From, r => r.To);
        _ = RuleFor(r => r.Jurisdiction).NotEmpty().OneOf(ComplianceRegimes.Jurisdictions).OverridePropertyName("jurisdiction");
    }
}
