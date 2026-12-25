// <copyright file="RecordIntercompanyTransactionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CorporateGroup;
using FluentValidation;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Validates <see cref="RecordIntercompanyTransactionCommand"/>.</summary>
public sealed class RecordIntercompanyTransactionCommandValidator : AbstractValidator<RecordIntercompanyTransactionCommand>
{
    private const decimal MaxAmount = 99_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="RecordIntercompanyTransactionCommandValidator"/> class.</summary>
    public RecordIntercompanyTransactionCommandValidator()
    {
        _ = RuleFor(c => c.SellerCompanyId)
            .NotEmpty()
            .Must((command, seller) => seller is null || seller != command.BuyerCompanyId)
            .WithMessage("The seller company and the buyer company must be different.");
        _ = RuleFor(c => c.BuyerCompanyId).NotEmpty();
        _ = RuleFor(c => c.TransactionType)
            .Must(type => type is null || CorporateIntercompanyVocabulary.TransactionTypes.Contains(type, StringComparer.Ordinal))
            .WithMessage("The selected transaction type is invalid.");
        _ = RuleFor(c => c.TransactionDate).NotNull();
        _ = RuleFor(c => c.Currency).Length(3);
        _ = RuleFor(c => c.NetAmount).NotNull().GreaterThanOrEqualTo(0.0001m).LessThanOrEqualTo(MaxAmount);
        _ = RuleFor(c => c.TaxAmount).GreaterThanOrEqualTo(0m).LessThanOrEqualTo(MaxAmount);
        _ = RuleFor(c => c.Description).MaximumLength(500);
        _ = RuleFor(c => c.Reference).MaximumLength(60);
        _ = RuleForEach(c => c.Lines).ChildRules(line =>
        {
            _ = line.RuleFor(l => l.Description).NotEmpty().MaximumLength(500);
            _ = line.RuleFor(l => l.Quantity).GreaterThan(0m);
            _ = line.RuleFor(l => l.UnitPrice).GreaterThanOrEqualTo(0m);
        });
    }
}
