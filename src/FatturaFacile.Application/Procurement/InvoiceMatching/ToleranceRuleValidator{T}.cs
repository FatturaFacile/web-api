// <copyright file="ToleranceRuleValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The rules of a tolerance rule, shared by its creation and its update (Laravel "InvoiceMatchToleranceRuleRequest").
/// </summary>
/// <typeparam name="T">The command.</typeparam>
public abstract class ToleranceRuleValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ToleranceRuleValidator{T}"/> class.
    /// </summary>
    /// <param name="input">Reads the input of the command.</param>
    protected ToleranceRuleValidator(Func<T, ToleranceRuleInput> input)
    {
        ArgumentNullException.ThrowIfNull(input);
        _ = RuleFor(command => command).Custom((command, context) => Check(input(command), context));
    }

    private static void Check(ToleranceRuleInput input, ValidationContext<T> context)
    {
        FulfilmentValidation.RequiredText(input.Name, "name", InvoiceMatchToleranceRule.NameMaxLength, context);
        CheckScope(input, context);
        FulfilmentValidation.OptionalText(input.ItemCategory, "item_category", InvoiceMatchToleranceRule.CategoryMaxLength, context);
        if (!string.IsNullOrEmpty(input.MatchType) && !InvoiceMatchTypes.All.Contains(input.MatchType, StringComparer.Ordinal))
        {
            context.AddFailure("match_type", "The selected match type is invalid.");
        }

        if (input.Priority is { } priority && (priority < 1 || priority > ToleranceRuleLimits.MaxPriority))
        {
            context.AddFailure("priority", priority < 1 ? "The priority field must be at least 1." : "The priority field must not be greater than 65535.");
        }

        Amount(input.PriceTolerancePercent, "price_tolerance_percent", ToleranceRuleLimits.MaxPercent, required: true, context);
        Amount(input.PriceToleranceAmount, "price_tolerance_amount", ToleranceRuleLimits.MaxPriceAmount, required: true, context);
        Amount(input.QuantityTolerancePercent, "quantity_tolerance_percent", ToleranceRuleLimits.MaxPercent, required: false, context);
        Amount(input.QuantityToleranceAmount, "quantity_tolerance_amount", ToleranceRuleLimits.MaxQuantityAmount, required: false, context);
        if (!string.IsNullOrEmpty(input.Currency) && input.Currency.Length != 3)
        {
            context.AddFailure("currency", "The currency field must be 3 characters.");
        }

        FulfilmentValidation.OptionalText(input.Notes, "notes", InvoiceMatchToleranceRule.NotesMaxLength, context);
    }

    private static void CheckScope(ToleranceRuleInput input, ValidationContext<T> context)
    {
        if (string.IsNullOrWhiteSpace(input.Scope))
        {
            context.AddFailure("scope", "The scope field is required.");
            return;
        }

        if (!ToleranceScopes.All.Contains(input.Scope.Trim(), StringComparer.Ordinal))
        {
            context.AddFailure("scope", "The selected scope is invalid.");
            return;
        }

        if (string.Equals(input.Scope.Trim(), ToleranceScopes.Supplier, StringComparison.Ordinal) && input.SupplierId is null)
        {
            context.AddFailure("supplier_id", "The supplier id field is required when scope is supplier.");
        }

        if (string.Equals(input.Scope.Trim(), ToleranceScopes.ItemCategory, StringComparison.Ordinal) && string.IsNullOrWhiteSpace(input.ItemCategory))
        {
            context.AddFailure("item_category", "The item category field is required when scope is item_category.");
        }
    }

    private static void Amount(decimal? value, string field, decimal max, bool required, ValidationContext<T> context)
    {
        var label = field.Replace('_', ' ');
        if (value is not { } number)
        {
            if (required)
            {
                context.AddFailure(field, $"The {label} field is required.");
            }

            return;
        }

        if (number < 0m)
        {
            context.AddFailure(field, $"The {label} field must be at least 0.");
        }
        else if (number > max)
        {
            context.AddFailure(field, $"The {label} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }
}
