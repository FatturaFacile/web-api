// <copyright file="CreateFiscalRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.FiscalEngine;
using FluentValidation;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// Validates a new rule (Laravel "StoreFiscalRuleRequest").
/// </summary>
public sealed class CreateFiscalRuleCommandValidator : OptionalFieldValidator<CreateFiscalRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateFiscalRuleCommandValidator"/> class.</summary>
    public CreateFiscalRuleCommandValidator()
    {
        _ = RuleFor(c => c.Country.Value)
            .Must(FiscalEngineFormats.IsCountry)
            .WithMessage("The country field must be 2 letters.")
            .OverridePropertyName("country");
        RequiredChoice(c => c.RuleType, "rule_type", FiscalRuleTypes.All, _ => true);
        _ = RuleFor(c => c.Code.Value)
            .Must(FiscalEngineFormats.IsCode)
            .WithMessage("The code field is required and may hold up to 60 letters, digits, dots, dashes and underscores.")
            .OverridePropertyName("code");
        _ = RuleFor(c => c.ValueDecimal.Value)
            .NotNull()
            .When(c => c.Value.Value is null)
            .WithMessage("The value decimal field is required when value is not present.")
            .OverridePropertyName("value_decimal");
        _ = RuleFor(c => c.ValueDecimal.Value)
            .Must(FiscalEngineFormats.IsRuleValue)
            .WithMessage("The value decimal field must be between -9999999999 and 9999999999.")
            .OverridePropertyName("value_decimal");
        _ = RuleFor(c => c.ValidFrom.Value)
            .NotNull()
            .WithMessage("The valid from field is required.")
            .OverridePropertyName("valid_from");
        _ = RuleFor(c => c.ValidTo.Value)
            .Must((command, validTo) => command.ValidFrom.Value is not { } from || validTo >= from)
            .When(c => c.ValidTo.Value is not null)
            .WithMessage("The valid to field must be a date after or equal to valid from.")
            .OverridePropertyName("valid_to");
        Text(c => c.LegalReference, "legal_reference", FiscalRule.LegalReferenceMaxLength);
        Text(c => c.Notes, "notes", FiscalRule.NotesMaxLength);
    }
}
