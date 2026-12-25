// <copyright file="RecordBenefitTestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.TransferPricing;
using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Validates <see cref="RecordBenefitTestCommand"/>.</summary>
public sealed class RecordBenefitTestCommandValidator : AbstractValidator<RecordBenefitTestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordBenefitTestCommandValidator"/> class.</summary>
    public RecordBenefitTestCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(RecordBenefitTestCommand command, ValidationContext<RecordBenefitTestCommand> context)
    {
        if (command.Verified is null)
        {
            TransferPricingChecks.Missing(context, "verified");
        }

        TransferPricingChecks.MaxLength(context, "description", command.Description, 5000);
        for (var index = 0; index < (command.Checklist?.Count ?? 0); index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"checklist.{index}.");
            var item = command.Checklist![index];
            if (item.Key is null)
            {
                TransferPricingChecks.Missing(context, prefix + "key");
            }

            TransferPricingChecks.OneOf(context, prefix + "key", item.Key, TransferPricingVocabulary.BenefitChecklist);
            if (item.Checked is null)
            {
                TransferPricingChecks.Missing(context, prefix + "checked");
            }

            TransferPricingChecks.MaxLength(context, prefix + "evidence_note", item.EvidenceNote, 2000);
        }
    }
}
