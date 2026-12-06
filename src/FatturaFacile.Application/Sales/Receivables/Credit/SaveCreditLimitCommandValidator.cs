// <copyright file="SaveCreditLimitCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Validates <see cref="SaveCreditLimitCommand"/> with the rules of Laravel "StoreCustomerCreditLimitRequest" and
/// "UpdateCustomerCreditLimitRequest": the customer, the currency, the granted limit, the reaction policy and the start of
/// the validity are required on create only. The period and the insurance consistency are checked by <see cref="CreditLimitService"/>.
/// </summary>
public sealed class SaveCreditLimitCommandValidator : CreditFieldValidator<SaveCreditLimitCommand>
{
    private readonly IRepository<Contact> _contacts;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveCreditLimitCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contact repository.</param>
    public SaveCreditLimitCommandValidator(IRepository<Contact> contacts)
    {
        ArgumentNullException.ThrowIfNull(contacts);
        _contacts = contacts;
        AddCustomerRules();
        AddCurrencyRules();
        AddAmountRules();
        AddInsuranceRules();
        AddValidityRules();
    }

    private static string Required(string field) => $"The {Label(field)} field is required.";

    private static bool Present<TValue>(SaveCreditLimitCommand command, Optional<TValue> value, bool requiredOnCreate) =>
        command.Id is null ? requiredOnCreate : value.HasValue;

    private void AddCustomerRules()
    {
        _ = RuleFor(c => c.CustomerId.Value).NotNull().WithMessage(Required("customer_id")).When(c => c.Id is null).OverridePropertyName("customer_id");
        _ = When(c => c.Id is null && c.CustomerId.Value is not null, () =>
            RuleFor(c => c.CustomerId.Value)
                .MustAsync((id, cancellationToken) => _contacts.AnyAsync(contact => contact.Id == id, cancellationToken))
                .WithMessage("The selected customer id is invalid.")
                .OverridePropertyName("customer_id"));
        RequiredChoice(c => c.ReactionPolicy, "reaction_policy", CreditWireValues.Reactions, c => c.Id is null);
    }

    private void AddCurrencyRules()
    {
        _ = RuleFor(c => c.Currency.Value).NotNull().WithMessage(Required("currency")).When(c => Present(c, c.Currency, requiredOnCreate: true)).OverridePropertyName("currency");
        _ = RuleFor(c => c.Currency.Value)
            .Must(code => code!.Trim().Length == CreditWireValues.CurrencyLength)
            .WithMessage("The currency field must be 3 characters.")
            .When(c => c.Currency.Value is not null)
            .OverridePropertyName("currency");
    }

    private void AddAmountRules()
    {
        Amount(c => c.GrantedLimit, "granted_limit", c => Present(c, c.GrantedLimit, requiredOnCreate: true));
        Amount(c => c.InsuredLimit, "insured_limit", c => c.Id is not null && c.InsuredLimit.HasValue);
        Amount(c => c.OverdueToleranceAmount, "overdue_tolerance_amount", c => c.Id is not null && c.OverdueToleranceAmount.HasValue);
        _ = RuleFor(c => c.CoveragePercentage.Value).NotNull().WithMessage(Required("coverage_percentage")).When(c => c.Id is not null && c.CoveragePercentage.HasValue).OverridePropertyName("coverage_percentage");
        _ = RuleFor(c => c.CoveragePercentage.Value)
            .Must(value => value is >= 0m and <= CreditWireValues.MaxPercentage)
            .WithMessage("The coverage percentage field must be between 0 and 100.")
            .When(c => c.CoveragePercentage.Value is not null)
            .OverridePropertyName("coverage_percentage");
        _ = RuleFor(c => c.MaxOverdueDays.Value)
            .Must(value => value >= 0)
            .WithMessage("The max overdue days field must be at least 0.")
            .When(c => c.MaxOverdueDays.Value is not null)
            .OverridePropertyName("max_overdue_days");
        _ = RuleFor(c => c.MaxOverdueDays.Value)
            .Must(value => value <= CreditWireValues.MaxOverdueDays)
            .WithMessage("The max overdue days field must not be greater than 3650.")
            .When(c => c.MaxOverdueDays.Value is not null)
            .OverridePropertyName("max_overdue_days");
    }

    private void AddInsuranceRules()
    {
        Text(c => c.InsurerName, "insurer_name", CreditLimit.InsurerNameMaxLength);
        Text(c => c.PolicyNumber, "policy_number", CreditLimit.PolicyNumberMaxLength);
        Text(c => c.Notes, "notes", CreditLimit.NotesMaxLength);
    }

    private void AddValidityRules()
    {
        _ = RuleFor(c => c.ValidFrom.Value).NotNull().WithMessage(Required("valid_from")).When(c => Present(c, c.ValidFrom, requiredOnCreate: true)).OverridePropertyName("valid_from");
        _ = RuleFor(c => c.IsActive.Value).NotNull().WithMessage("The is active field must be true or false.").When(c => c.Id is not null && c.IsActive.HasValue).OverridePropertyName("is_active");
    }
}
