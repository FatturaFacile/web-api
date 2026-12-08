// <copyright file="RecordItalianVatEntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.ItalianVat;
using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// Validates <see cref="RecordItalianVatEntryCommand"/>; the references are checked by the handler.
/// </summary>
public sealed class RecordItalianVatEntryCommandValidator : AbstractValidator<RecordItalianVatEntryCommand>
{
    /// <summary>The largest amount the numeric(15,2) columns hold.</summary>
    public const decimal MaxAmount = 9_999_999_999_999.99m;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecordItalianVatEntryCommandValidator"/> class.
    /// </summary>
    public RecordItalianVatEntryCommandValidator()
    {
        _ = RuleFor(c => c.SectionId).NotNull().WithMessage("The section id field is required.").OverridePropertyName("section_id");
        _ = RuleFor(c => c.EntryDate).NotNull().WithMessage("The entry date field is required.").OverridePropertyName("entry_date");
        _ = RuleFor(c => c.TaxableAmount)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The taxable amount field is required.")
            .GreaterThanOrEqualTo(0m).WithMessage("The taxable amount field must be at least 0.")
            .LessThanOrEqualTo(MaxAmount).WithMessage("The taxable amount field must not be greater than 9999999999999.99.")
            .OverridePropertyName("taxable_amount");
        _ = RuleFor(c => c.VatAmount)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(0m).WithMessage("The vat amount field must be at least 0.")
            .LessThanOrEqualTo(MaxAmount).WithMessage("The vat amount field must not be greater than 9999999999999.99.")
            .OverridePropertyName("vat_amount");
        _ = RuleFor(c => c.VatRate).InclusiveBetween(0m, 100m).WithMessage("The vat rate field must be between 0 and 100.").OverridePropertyName("vat_rate");
        _ = RuleFor(c => c.DeductionPercentage)
            .InclusiveBetween(0m, 100m).WithMessage("The deduction percentage field must be between 0 and 100.")
            .OverridePropertyName("deduction_percentage");
        _ = RuleFor(c => c.DocumentKind)
            .Must(kind => kind is null || ItalianVatVocabulary.DocumentKinds.Contains(kind, StringComparer.Ordinal))
            .WithMessage("The selected document kind is invalid.")
            .OverridePropertyName("document_kind");
        _ = RuleFor(c => c.NonDeductibleReason)
            .Must(reason => reason is null || ItalianVatVocabulary.NonDeductibleReasons.Contains(reason, StringComparer.Ordinal))
            .WithMessage("The selected non deductible reason is invalid.")
            .OverridePropertyName("non_deductible_reason");
        _ = RuleFor(c => c.DocumentNumber).AtMost(50, "document number").OverridePropertyName("document_number");
        _ = RuleFor(c => c.DocumentTypeCode).AtMost(4, "document type code").OverridePropertyName("document_type_code");
        _ = RuleFor(c => c.CounterpartyName).AtMost(200, "counterparty name").OverridePropertyName("counterparty_name");
        _ = RuleFor(c => c.CounterpartyVat).AtMost(30, "counterparty vat").OverridePropertyName("counterparty_vat");
        _ = RuleFor(c => c.VatNature).AtMost(6, "vat nature").OverridePropertyName("vat_nature");
        _ = RuleFor(c => c.SourceType).AtMost(40, "source type").OverridePropertyName("source_type");
        _ = RuleFor(c => c.Notes).AtMost(2000, "notes").OverridePropertyName("notes");
    }
}
