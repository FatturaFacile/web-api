// <copyright file="PayableBatchCriteriaValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The rules of the Laravel "PayablesBatchCriteriaRequest", shared by the preview (the tick lists are optional) and the creation
/// of a batch (the invoices are required and the credit note list must be present).
/// </summary>
/// <typeparam name="T">The validated request.</typeparam>
public abstract class PayableBatchCriteriaValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PayableBatchCriteriaValidator{T}"/> class.
    /// </summary>
    /// <param name="criteria">Reads the criteria of the request.</param>
    /// <param name="contacts">The suppliers (tenant scoped).</param>
    /// <param name="creating">Whether the request creates the batch.</param>
    protected PayableBatchCriteriaValidator(Func<T, PayableBatchCriteriaInput> criteria, IRepository<Contact> contacts, bool creating)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        ArgumentNullException.ThrowIfNull(contacts);
        _ = RuleFor(c => criteria(c).CutoffDate.Value)
            .NotEmpty()
            .WithMessage("The cutoff date field is required.")
            .OverridePropertyName("cutoff_date");
        _ = RuleFor(c => criteria(c).CutoffDate.Value)
            .Must(value => PayableInputs.Day(value) is not null)
            .WithMessage("The cutoff date field must be a valid date.")
            .When(c => !string.IsNullOrWhiteSpace(criteria(c).CutoffDate.Value))
            .OverridePropertyName("cutoff_date");
        _ = RuleFor(c => criteria(c).PrioritizeSkonto.Value)
            .NotNull()
            .WithMessage("The prioritize skonto field is required.")
            .OverridePropertyName("prioritize_skonto");
        _ = RuleFor(c => criteria(c).Currency.Value)
            .Must(value => value!.Trim().Length == 3)
            .WithMessage("The currency field must be 3 characters.")
            .When(c => !string.IsNullOrWhiteSpace(criteria(c).Currency.Value))
            .OverridePropertyName("currency");
        _ = When(c => criteria(c).SupplierId.Value is not null, () =>
            RuleFor(c => criteria(c).SupplierId.Value)
                .MustAsync(async (id, cancellationToken) => await contacts.AnyAsync(contact => contact.Id == id, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected supplier id is invalid.")
                .OverridePropertyName("supplier_id"));
        TickList(c => criteria(c).ItemIds, "item_ids", required: creating, notEmpty: creating);
        TickList(c => criteria(c).SetOffIds, "set_off_ids", required: creating, notEmpty: false);
    }

    private void TickList(Func<T, Optional<IReadOnlyList<string>?>> read, string name, bool required, bool notEmpty)
    {
        var label = name.Replace('_', ' ');
        if (required)
        {
            _ = RuleFor(c => read(c).HasValue)
                .Must(present => present)
                .WithMessage("The " + label + " field must be present.")
                .OverridePropertyName(name);
            _ = RuleFor(c => read(c).Value)
                .NotNull()
                .WithMessage("The " + label + " field must be an array.")
                .When(c => read(c).HasValue)
                .OverridePropertyName(name);
        }

        _ = RuleFor(c => read(c).Value!.Count)
            .LessThanOrEqualTo(PayableRuleLimits.MaxTicked)
            .WithMessage("The " + label + " field must not have more than " + PayableRuleLimits.MaxTicked.ToString(CultureInfo.InvariantCulture) + " items.")
            .When(c => read(c).Value is not null)
            .OverridePropertyName(name);
        if (notEmpty)
        {
            _ = RuleFor(c => read(c).Value!.Count)
                .GreaterThanOrEqualTo(1)
                .WithMessage("The " + label + " field must have at least 1 items.")
                .When(c => read(c).Value is not null)
                .OverridePropertyName(name);
        }

        _ = RuleFor(c => c)
            .Custom((request, context) =>
            {
                var values = read(request).Value;
                for (var index = 0; values is not null && index < values.Count; index++)
                {
                    if (PayableInputs.Id(values[index]) is null)
                    {
                        var key = name + "." + index.ToString(CultureInfo.InvariantCulture);
                        context.AddFailure(key, "The " + key.Replace('_', ' ') + " field must be a valid UUID.");
                    }
                }
            });
    }
}
