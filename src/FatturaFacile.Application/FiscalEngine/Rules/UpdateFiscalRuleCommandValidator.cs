// <copyright file="UpdateFiscalRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.FiscalEngine;
using FluentValidation;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// Validates the changes of a rule (Laravel "UpdateFiscalRuleRequest").
/// </summary>
public sealed class UpdateFiscalRuleCommandValidator : OptionalFieldValidator<UpdateFiscalRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateFiscalRuleCommandValidator"/> class.</summary>
    public UpdateFiscalRuleCommandValidator()
    {
        _ = RuleFor(c => c.ValueDecimal.Value)
            .Must(FiscalEngineFormats.IsRuleValue)
            .WithMessage("The value decimal field must be between -9999999999 and 9999999999.")
            .OverridePropertyName("value_decimal");
        _ = RuleFor(c => c.ValidFrom.Value)
            .NotNull()
            .When(c => c.ValidFrom.HasValue)
            .WithMessage("The valid from field must match the format Y-m-d.")
            .OverridePropertyName("valid_from");
        _ = RuleFor(c => c.IsActive.Value)
            .NotNull()
            .When(c => c.IsActive.HasValue)
            .WithMessage("The is active field must be true or false.")
            .OverridePropertyName("is_active");
        Text(c => c.LegalReference, "legal_reference", FiscalRule.LegalReferenceMaxLength);
        Text(c => c.Notes, "notes", FiscalRule.NotesMaxLength);
    }
}
