// <copyright file="BankRuleValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// Validates the fields of a reconciliation rule with the rules of Laravel "StoreReconciliationRuleRequest": the name and the
/// category are required when a rule is created, and each field that is sent has to fit its limits.
/// </summary>
/// <typeparam name="T">The command type.</typeparam>
public abstract class BankRuleValidator<T> : AbstractValidator<T>
    where T : BankRuleFields
{
    private const decimal MaxAmountLimit = 9_999_999_999_999m;
    private const decimal MaxToleranceLimit = 1_000_000m;

    /// <summary>
    /// Initializes a new instance of the <see cref="BankRuleValidator{T}"/> class.
    /// </summary>
    /// <param name="creating">Whether the command creates a rule (name and category are then required).</param>
    /// <param name="rules">The rule repository.</param>
    /// <param name="accounts">The ledger account repository.</param>
    protected BankRuleValidator(bool creating, IRepository<BankReconciliationRule> rules, IRepository<LedgerAccount> accounts)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(accounts);
        AddNameRules(creating, rules);
        AddCategoryRules(creating);

        _ = When(c => c.Priority.HasValue, () =>
            RuleFor(c => c.Priority.Value)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("The priority field must be an integer.")
                .InclusiveBetween(1, 100_000)
                .WithMessage("The priority field must be between 1 and 100000.")
                .OverridePropertyName("priority"));

        _ = When(c => c.IsActive.HasValue, () =>
            RuleFor(c => c.IsActive.Value)
                .NotNull()
                .WithMessage("The is active field must be true or false.")
                .OverridePropertyName("is_active"));

        _ = When(c => c.Direction.Value is not null, () =>
            RuleFor(c => c.Direction.Value)
                .Must(BankingVocabulary.IsDirection)
                .WithMessage("The selected direction is invalid.")
                .OverridePropertyName("direction"));

        AddAmountRules();
        AddTextRules();

        _ = When(c => c.LedgerAccountCode.Value is not null, () =>
            RuleFor(c => c.LedgerAccountCode.Value)
                .Cascade(CascadeMode.Stop)
                .Must(BankingVocabulary.IsLedgerAccountCode)
                .WithMessage("The ledger account code field format is invalid.")
                .MustAsync(async (code, cancellationToken) => await accounts.AnyAsync(a => a.AccountCode == code, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected ledger account code is invalid.")
                .OverridePropertyName("ledger_account_code"));
    }

    private static string Text(string field) => $"The {field} field must not be greater than 140 characters.";

    private void AddNameRules(bool creating, IRepository<BankReconciliationRule> rules)
    {
        _ = When(c => creating || c.Name.HasValue, () =>
            RuleFor(c => c.Name.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The name field is required.")
                .MaximumLength(BankReconciliationRule.NameMaxLength)
                .WithMessage("The name field must not be greater than 120 characters.")
                .MustAsync(async (command, name, cancellationToken) =>
                {
                    var own = command.RuleId;
                    return !await rules.AnyAsync(r => r.Name == name && (own == null || r.Id != own), cancellationToken).ConfigureAwait(false);
                })
                .WithMessage("The name has already been taken.")
                .OverridePropertyName("name"));
    }

    private void AddCategoryRules(bool creating)
    {
        _ = When(c => creating || c.Category.HasValue, () =>
            RuleFor(c => c.Category.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The category field is required.")
                .Must(value => BankingVocabulary.NonInvoiceCategories.Contains(value, StringComparer.Ordinal))
                .WithMessage("The selected category is invalid.")
                .OverridePropertyName("category"));
    }

    private void AddAmountRules()
    {
        _ = When(c => c.ExpectedAmount.Value is not null, () =>
            RuleFor(c => c.ExpectedAmount.Value)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0m)
                .WithMessage("The expected amount field must be greater than 0.")
                .LessThanOrEqualTo(MaxAmountLimit)
                .WithMessage("The expected amount field must not be greater than 9999999999999.")
                .OverridePropertyName("expected_amount"));

        _ = When(c => c.AmountTolerance.HasValue, () =>
            RuleFor(c => c.AmountTolerance.Value)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("The amount tolerance field must be a number.")
                .InclusiveBetween(0m, MaxToleranceLimit)
                .WithMessage("The amount tolerance field must be between 0 and 1000000.")
                .OverridePropertyName("amount_tolerance"));

        _ = When(c => c.MinAmount.Value is not null, () =>
            RuleFor(c => c.MinAmount.Value)
                .InclusiveBetween(0m, MaxAmountLimit)
                .WithMessage("The min amount field must be between 0 and 9999999999999.")
                .OverridePropertyName("min_amount"));

        _ = When(c => c.MaxAmount.Value is not null, () =>
            RuleFor(c => c.MaxAmount.Value)
                .Cascade(CascadeMode.Stop)
                .InclusiveBetween(0m, MaxAmountLimit)
                .WithMessage("The max amount field must be between 0 and 9999999999999.")
                .Must((command, max) => command.MinAmount.Value is not { } min || max >= min)
                .WithMessage("The max amount field must be greater than or equal to the min amount.")
                .OverridePropertyName("max_amount"));
    }

    private void AddTextRules()
    {
        _ = When(c => c.ReferenceContains.Value is not null, () =>
            RuleFor(c => c.ReferenceContains.Value)
                .MaximumLength(BankReconciliationRule.TextMaxLength)
                .WithMessage(Text("reference contains"))
                .OverridePropertyName("reference_contains"));

        _ = When(c => c.DescriptionContains.Value is not null, () =>
            RuleFor(c => c.DescriptionContains.Value)
                .MaximumLength(BankReconciliationRule.TextMaxLength)
                .WithMessage(Text("description contains"))
                .OverridePropertyName("description_contains"));

        _ = When(c => c.CounterpartyNameContains.Value is not null, () =>
            RuleFor(c => c.CounterpartyNameContains.Value)
                .MaximumLength(BankReconciliationRule.TextMaxLength)
                .WithMessage(Text("counterparty name contains"))
                .OverridePropertyName("counterparty_name_contains"));

        _ = When(c => c.CounterpartyIban.Value is not null, () =>
            RuleFor(c => c.CounterpartyIban.Value)
                .Must(BankingVocabulary.IsIbanShape)
                .WithMessage("The counterparty iban field format is invalid.")
                .OverridePropertyName("counterparty_iban"));
    }
}
