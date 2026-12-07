// <copyright file="AddIntercompanyMappingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Validates <see cref="AddIntercompanyMappingCommand"/> (Laravel "StoreIntercompanyMappingRequest"): the type comes from its vocabulary
/// and the first account is required.
/// </summary>
public sealed class AddIntercompanyMappingCommandValidator : AbstractValidator<AddIntercompanyMappingCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddIntercompanyMappingCommandValidator"/> class.
    /// </summary>
    public AddIntercompanyMappingCommandValidator()
    {
        _ = RuleFor(c => c.MappingType)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The mapping type field is required.")
            .Must(value => ConsolidationVocabulary.Has(ConsolidationVocabulary.MappingTypes, value))
            .WithMessage("The selected mapping type is invalid.")
            .OverridePropertyName("mapping_type");
        _ = RuleFor(c => c.AccountAId)
            .NotNull()
            .WithMessage("The account a id field is required.")
            .OverridePropertyName("account_a_id");
    }
}
