// <copyright file="SupplierTermValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The rules of the Laravel "SupplierTermRequest", shared by the creation (the supplier and the discount are required) and the
/// update (the supplier is prohibited and every field is optional) of a cash-discount agreement.
/// </summary>
/// <typeparam name="T">The validated request.</typeparam>
public abstract class SupplierTermValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SupplierTermValidator{T}"/> class.
    /// </summary>
    /// <param name="read">Reads the body of the request.</param>
    /// <param name="contacts">The suppliers (tenant scoped).</param>
    /// <param name="creating">Whether the request creates the agreement.</param>
    protected SupplierTermValidator(Func<T, SupplierTermInput> read, IRepository<Contact> contacts, bool creating)
    {
        ArgumentNullException.ThrowIfNull(read);
        ArgumentNullException.ThrowIfNull(contacts);
        Supplier(read, contacts, creating);
        Discount(read, creating);
        Texts(read, creating);
        Validity(read);
    }

    private void Supplier(Func<T, SupplierTermInput> read, IRepository<Contact> contacts, bool creating)
    {
        if (!creating)
        {
            _ = RuleFor(r => read(r).SupplierId.Value)
                .Null()
                .WithMessage("The supplier id field is prohibited.")
                .OverridePropertyName("supplier_id");
            return;
        }

        _ = RuleFor(r => read(r).SupplierId.Value)
            .NotNull()
            .WithMessage("The supplier id field is required.")
            .OverridePropertyName("supplier_id");
        _ = RuleFor(r => read(r).SupplierId.Value)
            .MustAsync(async (id, cancellationToken) => await contacts.AnyAsync(contact => contact.Id == id, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected supplier id is invalid.")
            .When(r => read(r).SupplierId.Value is not null)
            .OverridePropertyName("supplier_id");
    }

    private void Discount(Func<T, SupplierTermInput> read, bool creating)
    {
        _ = RuleFor(r => read(r).SkontoPercentage.Value)
            .Must(value => value > 0m)
            .WithMessage("The skonto percentage field must be greater than 0.")
            .When(r => read(r).SkontoPercentage.Value is not null)
            .OverridePropertyName("skonto_percentage");
        _ = RuleFor(r => read(r).SkontoPercentage.Value)
            .Must(value => value <= PayableRuleLimits.SkontoMaxPercentage)
            .WithMessage("The skonto percentage field must not be greater than 100.")
            .When(r => read(r).SkontoPercentage.Value is not null)
            .OverridePropertyName("skonto_percentage");
        _ = RuleFor(r => read(r).SkontoDays.Value)
            .Must(value => value >= 0)
            .WithMessage("The skonto days field must be at least 0.")
            .When(r => read(r).SkontoDays.Value is not null)
            .OverridePropertyName("skonto_days");
        _ = RuleFor(r => read(r).SkontoDays.Value)
            .Must(value => value <= PayableRuleLimits.SkontoMaxDays)
            .WithMessage("The skonto days field must not be greater than " + PayableRuleLimits.SkontoMaxDays.ToString(CultureInfo.InvariantCulture) + ".")
            .When(r => read(r).SkontoDays.Value is not null)
            .OverridePropertyName("skonto_days");
        _ = RuleFor(r => read(r).NetDays.Value)
            .Must(value => value >= 0)
            .WithMessage("The net days field must be at least 0.")
            .When(r => read(r).NetDays.Value is not null)
            .OverridePropertyName("net_days");
        _ = RuleFor(r => read(r).NetDays.Value)
            .Must(value => value <= PayableRuleLimits.NetDaysMax)
            .WithMessage("The net days field must not be greater than " + PayableRuleLimits.NetDaysMax.ToString(CultureInfo.InvariantCulture) + ".")
            .When(r => read(r).NetDays.Value is not null)
            .OverridePropertyName("net_days");
        if (!creating)
        {
            return;
        }

        _ = RuleFor(r => read(r).SkontoPercentage.Value)
            .NotNull()
            .WithMessage("The skonto percentage field is required when skonto days is present.")
            .When(r => read(r).SkontoDays.Value is not null)
            .OverridePropertyName("skonto_percentage");
        _ = RuleFor(r => read(r).SkontoDays.Value)
            .NotNull()
            .WithMessage("The skonto days field is required when skonto percentage is present.")
            .When(r => read(r).SkontoPercentage.Value is not null)
            .OverridePropertyName("skonto_days");
    }

    private void Texts(Func<T, SupplierTermInput> read, bool creating)
    {
        if (creating)
        {
            _ = RuleFor(r => read(r).Clause.Value)
                .NotEmpty()
                .WithMessage("The clause field is required when skonto percentage is not present.")
                .When(r => read(r).SkontoPercentage.Value is null)
                .OverridePropertyName("clause");
        }

        _ = RuleFor(r => read(r).Clause.Value)
            .MaximumLength(PayableRuleLimits.ClauseMaxLength)
            .WithMessage("The clause field must not be greater than 255 characters.")
            .OverridePropertyName("clause");
        _ = RuleFor(r => read(r).Reference.Value)
            .MaximumLength(PayableRuleLimits.ReferenceMaxLength)
            .WithMessage("The reference field must not be greater than 100 characters.")
            .OverridePropertyName("reference");
        _ = RuleFor(r => read(r).Notes.Value)
            .MaximumLength(PayableRuleLimits.NotesMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.")
            .OverridePropertyName("notes");
    }

    private void Validity(Func<T, SupplierTermInput> read)
    {
        _ = RuleFor(r => read(r).ValidFrom.Value)
            .Must(value => PayableInputs.Day(value) is not null)
            .WithMessage("The valid from field must be a valid date.")
            .When(r => !string.IsNullOrWhiteSpace(read(r).ValidFrom.Value))
            .OverridePropertyName("valid_from");
        _ = RuleFor(r => read(r).ValidTo.Value)
            .Must(value => PayableInputs.Day(value) is not null)
            .WithMessage("The valid to field must be a valid date.")
            .When(r => !string.IsNullOrWhiteSpace(read(r).ValidTo.Value))
            .OverridePropertyName("valid_to");
        _ = RuleFor(r => read(r).ValidTo.Value)
            .Must((request, value) => PayableInputs.Day(value)!.Value >= PayableInputs.Day(read(request).ValidFrom.Value)!.Value)
            .WithMessage("The valid to field must be a date after or equal to valid from.")
            .When(r => PayableInputs.Day(read(r).ValidTo.Value) is not null && PayableInputs.Day(read(r).ValidFrom.Value) is not null)
            .OverridePropertyName("valid_to");
    }
}
