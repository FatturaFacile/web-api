// <copyright file="RunInputChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.TransferPricing;
using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The rules of a preview and of a simulation.</summary>
public static class RunInputChecks
{
    private const int MaxOverrides = 500;

    private const decimal MinRate = 0.000001m;

    private const decimal MaxRate = 100_000m;

    /// <summary>Validates an input.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="input">The input.</param>
    /// <param name="context">The validation context.</param>
    public static void Validate<T>(RunInput input, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(context);
        Period(input, context);
        Scope(input, context);
        TransferPricingChecks.OneOf(context, "currency", input.Currency, TransferPricingVocabulary.Currencies);
        TransferPricingChecks.MaxLength(context, "notes", input.Notes, 2000);
        TransferPricingChecks.Range(context, "exchange_rate", input.ExchangeRate, MinRate, MaxRate);
        Overrides(input.Overrides ?? [], context);
    }

    /// <summary>Validates a reclassification.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="prefix">The field prefix.</param>
    /// <param name="item">The reclassification.</param>
    public static void Override<T>(ValidationContext<T> context, string prefix, RunOverrideInput item)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(item);
        TransferPricingChecks.Required(context, prefix + "source_reference_id", new Optional<string?>(item.SourceReferenceId), 64, creating: true);
        TransferPricingChecks.Required(context, prefix + "classification", new Optional<string?>(item.Classification), 32, creating: true);
        TransferPricingChecks.OneOf(context, prefix + "classification", item.Classification, TransferPricingVocabulary.CostClassifications);
        TransferPricingChecks.Required(context, prefix + "note", new Optional<string?>(item.Note), 1000, creating: true);
        if (!string.IsNullOrWhiteSpace(item.Note) && item.Note.Trim().Length < 3)
        {
            context.AddFailure(prefix + "note", "The note field must be at least 3 characters.");
        }
    }

    private static void Period<T>(RunInput input, ValidationContext<T> context)
    {
        if (input.PeriodStart is null)
        {
            TransferPricingChecks.Missing(context, "period_start");
        }

        if (input.PeriodEnd is null)
        {
            TransferPricingChecks.Missing(context, "period_end");
        }
        else if (input.PeriodEnd < input.PeriodStart)
        {
            context.AddFailure("period_end", "The period end field must be a date after or equal to period start.");
        }

        TransferPricingChecks.OneOf(context, "period_kind", input.PeriodKind, TransferPricingVocabulary.PeriodKinds);
    }

    private static void Scope<T>(RunInput input, ValidationContext<T> context)
    {
        if (input.AgreementIds is not { Count: > 0 } ids)
        {
            TransferPricingChecks.Missing(context, "agreement_ids");
        }
        else if (ids.Any(id => id is null))
        {
            context.AddFailure("agreement_ids", "The selected agreement ids is invalid.");
        }
    }

    private static void Overrides<T>(IReadOnlyList<RunOverrideInput> items, ValidationContext<T> context)
    {
        if (items.Count > MaxOverrides)
        {
            context.AddFailure("overrides", "The overrides field must not have more than 500 items.");
            return;
        }

        for (var index = 0; index < items.Count; index++)
        {
            Override(context, string.Create(CultureInfo.InvariantCulture, $"overrides.{index}."), items[index]);
        }
    }
}
