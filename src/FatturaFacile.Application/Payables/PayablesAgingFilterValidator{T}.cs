// <copyright file="PayablesAgingFilterValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The rules of the Laravel "PayablesAgingRequest" for the queries that carry a <see cref="PayablesAgingFilter"/>.
/// </summary>
/// <typeparam name="T">The validated query.</typeparam>
public abstract class PayablesAgingFilterValidator<T> : AbstractValidator<T>
{
    private static readonly string[] Locales = ["it", "de", "fr", "en"];

    /// <summary>
    /// Initializes a new instance of the <see cref="PayablesAgingFilterValidator{T}"/> class.
    /// </summary>
    /// <param name="filter">Reads the filter of the query.</param>
    protected PayablesAgingFilterValidator(Func<T, PayablesAgingFilter> filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        _ = RuleFor(q => filter(q).AsOf)
            .Must(value => PayableInputs.Day(value) is not null)
            .WithMessage("The as of field must be a valid date.")
            .When(q => !string.IsNullOrWhiteSpace(filter(q).AsOf))
            .OverridePropertyName("as_of");
        _ = RuleFor(q => filter(q).SupplierId)
            .Must(value => PayableInputs.Id(value) is not null)
            .WithMessage("The supplier id field must be a valid UUID.")
            .When(q => !string.IsNullOrWhiteSpace(filter(q).SupplierId))
            .OverridePropertyName("supplier_id");
        _ = RuleFor(q => filter(q).Currency)
            .Must(value => value!.Trim().Length == 3)
            .WithMessage("The currency field must be 3 characters.")
            .When(q => !string.IsNullOrWhiteSpace(filter(q).Currency))
            .OverridePropertyName("currency");
        _ = RuleFor(q => filter(q).Detail)
            .Must(PayableInputs.IsBoolean)
            .WithMessage("The detail field must be true or false.")
            .When(q => !string.IsNullOrWhiteSpace(filter(q).Detail))
            .OverridePropertyName("detail");
        _ = RuleFor(q => filter(q).Locale)
            .Must(value => Locales.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected locale is invalid.")
            .When(q => !string.IsNullOrWhiteSpace(filter(q).Locale))
            .OverridePropertyName("locale");
    }
}
