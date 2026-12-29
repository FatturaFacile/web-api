// <copyright file="RecordLex398EntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>Validates <see cref="RecordLex398EntryCommand"/>.</summary>
public sealed class RecordLex398EntryCommandValidator : AbstractValidator<RecordLex398EntryCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordLex398EntryCommandValidator"/> class.</summary>
    public RecordLex398EntryCommandValidator()
    {
        _ = RuleFor(x => x.EntryDate).NotNull().OverridePropertyName("entry_date");
        _ = RuleFor(x => x.DocumentNumber).NotEmpty().MaximumLength(60).OverridePropertyName("document_number");
        _ = RuleFor(x => x.Counterparty).MaximumLength(255).OverridePropertyName("counterparty");
        _ = RuleFor(x => x.Description).MaximumLength(500).OverridePropertyName("description");
        _ = RuleFor(x => x.TaxableAmount).NotNull().PrecisionScale(14, 2, ignoreTrailingZeros: true).OverridePropertyName("taxable_amount");
        _ = RuleFor(x => x.VatRate).InclusiveBetween(0m, 100m).PrecisionScale(5, 2, ignoreTrailingZeros: true).OverridePropertyName("vat_rate");
        _ = RuleFor(x => x.VatAmount).PrecisionScale(14, 2, ignoreTrailingZeros: true).OverridePropertyName("vat_amount");
    }
}
