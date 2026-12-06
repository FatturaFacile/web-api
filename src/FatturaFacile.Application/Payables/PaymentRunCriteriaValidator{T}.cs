// <copyright file="PaymentRunCriteriaValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The rules of the Laravel "PaymentRunCriteriaRequest", shared by the preview and the creation of a payment run. The bank
/// account is checked for its format only: the treasury bank accounts are not part of this API yet.
/// </summary>
/// <typeparam name="T">The validated request.</typeparam>
public abstract class PaymentRunCriteriaValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentRunCriteriaValidator{T}"/> class.
    /// </summary>
    /// <param name="criteria">Reads the criteria of the request.</param>
    /// <param name="contacts">The suppliers (tenant scoped).</param>
    /// <param name="calendar">The calendar of the tenant.</param>
    protected PaymentRunCriteriaValidator(Func<T, PaymentRunCriteriaInput> criteria, IRepository<Contact> contacts, ITenantCalendar calendar)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        ArgumentNullException.ThrowIfNull(contacts);
        ArgumentNullException.ThrowIfNull(calendar);
        _ = RuleFor(c => criteria(c).Currency.Value)
            .NotEmpty()
            .WithMessage("The currency field is required.")
            .OverridePropertyName("currency");
        _ = RuleFor(c => criteria(c).Currency.Value)
            .Must(value => value!.Trim().Length == 3)
            .WithMessage("The currency field must be 3 characters.")
            .When(c => !string.IsNullOrWhiteSpace(criteria(c).Currency.Value))
            .OverridePropertyName("currency");
        _ = RuleFor(c => criteria(c).CutoffDate.Value)
            .NotEmpty()
            .WithMessage("The cutoff date field is required.")
            .OverridePropertyName("cutoff_date");
        _ = RuleFor(c => criteria(c).CutoffDate.Value)
            .Must(value => PayableInputs.Day(value) is not null)
            .WithMessage("The cutoff date field must be a valid date.")
            .When(c => !string.IsNullOrWhiteSpace(criteria(c).CutoffDate.Value))
            .OverridePropertyName("cutoff_date");
        _ = RuleFor(c => criteria(c).ExecutionDate.Value)
            .NotEmpty()
            .WithMessage("The execution date field is required.")
            .OverridePropertyName("execution_date");
        _ = RuleFor(c => criteria(c).ExecutionDate.Value)
            .Must(value => PayableInputs.Day(value) is not null)
            .WithMessage("The execution date field must be a valid date.")
            .When(c => !string.IsNullOrWhiteSpace(criteria(c).ExecutionDate.Value))
            .OverridePropertyName("execution_date");
        _ = RuleFor(c => criteria(c).ExecutionDate.Value)
            .MustAsync(async (value, cancellationToken) => PayableInputs.Day(value)!.Value >= await calendar.TodayAsync(cancellationToken).ConfigureAwait(false))
            .WithMessage("The execution date field must be a date after or equal to today.")
            .When(c => PayableInputs.Day(criteria(c).ExecutionDate.Value) is not null)
            .OverridePropertyName("execution_date");
        _ = RuleFor(c => criteria(c).Notes.Value!.Length)
            .LessThanOrEqualTo(PayableRuleLimits.NotesMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.")
            .When(c => criteria(c).Notes.Value is not null)
            .OverridePropertyName("notes");
        TickList(c => criteria(c).SupplierIds, "supplier_ids", PayableRuleLimits.MaxSuppliers);
        TickList(c => criteria(c).ItemIds, "item_ids", PayableRuleLimits.MaxTicked);
        TickList(c => criteria(c).SetOffIds, "set_off_ids", PayableRuleLimits.MaxTicked);
        _ = RuleFor(c => c)
            .CustomAsync(async (request, context, cancellationToken) =>
            {
                var values = criteria(request).SupplierIds.Value;
                for (var index = 0; values is not null && index < values.Count; index++)
                {
                    if (PayableInputs.Id(values[index]) is not { } id)
                    {
                        continue;
                    }

                    if (!await contacts.AnyAsync(contact => contact.Id == id, cancellationToken).ConfigureAwait(false))
                    {
                        var key = "supplier_ids." + index.ToString(CultureInfo.InvariantCulture);
                        context.AddFailure(key, "The selected " + key.Replace('_', ' ') + " is invalid.");
                    }
                }
            });
    }

    private void TickList(Func<T, Optional<IReadOnlyList<string>?>> read, string name, int max)
    {
        var label = name.Replace('_', ' ');
        _ = RuleFor(c => read(c).Value!.Count)
            .LessThanOrEqualTo(max)
            .WithMessage("The " + label + " field must not have more than " + max.ToString(CultureInfo.InvariantCulture) + " items.")
            .When(c => read(c).Value is not null)
            .OverridePropertyName(name);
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
