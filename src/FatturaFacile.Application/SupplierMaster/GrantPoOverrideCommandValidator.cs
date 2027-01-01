// <copyright file="GrantPoOverrideCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of an override.</summary>
public sealed class GrantPoOverrideCommandValidator : AbstractValidator<GrantPoOverrideCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GrantPoOverrideCommandValidator"/> class.</summary>
    public GrantPoOverrideCommandValidator()
    {
        _ = RuleFor(c => c.Actions)
            .NotEmpty()
            .Must(a => a is null || (new HashSet<string>(a, StringComparer.Ordinal).Count == a.Count && a.All(x => SupplierMasterRules.Stages.Contains(x, StringComparer.Ordinal))))
            .OverridePropertyName("actions");
        _ = RuleFor(c => c.Reason)
            .Must(r => r?.Trim().Length >= SupplierMasterRules.MinReasonLength)
            .WithMessage("supplier_master.validation.reason_too_short")
            .MaximumLength(2000)
            .OverridePropertyName("reason");
    }
}
