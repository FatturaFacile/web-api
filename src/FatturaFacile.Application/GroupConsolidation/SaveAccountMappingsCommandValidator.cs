// <copyright file="SaveAccountMappingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.GroupConsolidation;
using FluentValidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Validates <see cref="SaveAccountMappingsCommand"/>.</summary>
public sealed class SaveAccountMappingsCommandValidator : AbstractValidator<SaveAccountMappingsCommand>
{
    private const int MaxMappings = 5000;

    /// <summary>Initializes a new instance of the <see cref="SaveAccountMappingsCommandValidator"/> class.</summary>
    public SaveAccountMappingsCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveAccountMappingsCommand command, ValidationContext<SaveAccountMappingsCommand> context)
    {
        if (command.Mappings is not { } mappings)
        {
            TransferPricingChecks.Missing(context, "mappings");
            return;
        }

        if (mappings.Count > MaxMappings)
        {
            context.AddFailure("mappings", "The mappings field must not have more than 5000 items.");
            return;
        }

        for (var index = 0; index < mappings.Count; index++)
        {
            var prefix = "mappings." + index.ToString(CultureInfo.InvariantCulture) + ".";
            Text(context, prefix + "source_account_code", mappings[index].SourceAccountCode, 40);
            Text(context, prefix + "group_account_code", mappings[index].GroupAccountCode, 20);
            TransferPricingChecks.OneOf(context, prefix + "ic_tag", string.IsNullOrWhiteSpace(mappings[index].IcTag) ? null : mappings[index].IcTag, GroupConsolidationVocabulary.IcTags);
        }
    }

    private static void Text(ValidationContext<SaveAccountMappingsCommand> context, string field, string? value, int limit)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            TransferPricingChecks.Missing(context, field);
            return;
        }

        TransferPricingChecks.MaxLength(context, field, value, limit);
    }
}
