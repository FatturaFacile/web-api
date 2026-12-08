// <copyright file="RecordItalianVatGoodsMovementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Goods;

/// <summary>
/// Validates <see cref="RecordItalianVatGoodsMovementCommand"/>.
/// </summary>
public sealed class RecordItalianVatGoodsMovementCommandValidator : AbstractValidator<RecordItalianVatGoodsMovementCommand>
{
    private const decimal MaxQuantity = 999_999_999_999.999m;

    private const decimal MaxValue = 9_999_999_999_999.99m;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecordItalianVatGoodsMovementCommandValidator"/> class.
    /// </summary>
    public RecordItalianVatGoodsMovementCommandValidator()
    {
        _ = RuleFor(c => c.MovementDate).NotNull().WithMessage("The movement date field is required.").OverridePropertyName("movement_date");
        _ = RuleFor(c => c.MovementType)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("The movement type field is required.")
            .Must(type => ItalianVatVocabulary.GoodsMovementTypes.Contains(type, StringComparer.Ordinal)).WithMessage("The selected movement type is invalid.")
            .OverridePropertyName("movement_type");
        _ = RuleFor(c => c.ContactId).NotNull().WithMessage("The contact id field is required.").OverridePropertyName("contact_id");
        _ = RuleFor(c => c.Description)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("The description field is required.")
            .MaximumLength(200).WithMessage("The description field must not be greater than 200 characters.")
            .OverridePropertyName("description");
        _ = RuleFor(c => c.Unit).MaximumLength(10).WithMessage("The unit field must not be greater than 10 characters.").OverridePropertyName("unit");
        _ = RuleFor(c => c.Quantity)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The quantity field is required.")
            .GreaterThan(0m).WithMessage("The quantity field must be greater than 0.")
            .LessThanOrEqualTo(MaxQuantity).WithMessage("The quantity field is too large.")
            .OverridePropertyName("quantity");
        _ = RuleFor(c => c.Value)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(0m).WithMessage("The value field must be at least 0.")
            .LessThanOrEqualTo(MaxValue).WithMessage("The value field is too large.")
            .OverridePropertyName("value");
        _ = RuleFor(c => c.DocumentNumber).MaximumLength(50).WithMessage("The document number field must not be greater than 50 characters.").OverridePropertyName("document_number");
        _ = RuleFor(c => c.Notes).MaximumLength(2000).WithMessage("The notes field must not be greater than 2000 characters.").OverridePropertyName("notes");
    }
}
