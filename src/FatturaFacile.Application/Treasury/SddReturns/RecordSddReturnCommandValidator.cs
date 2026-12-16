// <copyright file="RecordSddReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.SddReturns;

/// <summary>Validates a returned debit.</summary>
public sealed class RecordSddReturnCommandValidator : AbstractValidator<RecordSddReturnCommand>
{
    private const decimal MaxFee = 9_999_999_999_999.99m;

    /// <summary>Initializes a new instance of the <see cref="RecordSddReturnCommandValidator"/> class.</summary>
    public RecordSddReturnCommandValidator()
    {
        _ = RuleFor(c => c.CollectionItemId).NotNull().WithMessage("The collection item id field is required.").OverridePropertyName("collection_item_id");
        _ = RuleFor(c => c.ReasonCode)
            .NotEmpty().WithMessage("The reason code field is required.")
            .Must(code => code is null || SddReturnRules.IsReasonCode(code)).WithMessage("The reason code format is invalid.")
            .OverridePropertyName("reason_code");
        _ = RuleFor(c => c.Description).MaximumLength(SddReturnEvent.ReasonDescriptionMaxLength).OverridePropertyName("description");
        _ = RuleFor(c => c.BankFee).InclusiveBetween(0m, MaxFee).OverridePropertyName("bank_fee");
    }
}
