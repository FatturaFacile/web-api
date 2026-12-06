// <copyright file="SaveLedgerAccountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Validates <see cref="SaveLedgerAccountCommand"/> with the rules of Laravel "StoreChartOfAccountRequest".
/// </summary>
public sealed class SaveLedgerAccountCommandValidator : AbstractValidator<SaveLedgerAccountCommand>
{
    private readonly IRepository<LedgerAccount> _accounts;
    private readonly ILedgerReferenceLookup _references;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveLedgerAccountCommandValidator"/> class.
    /// </summary>
    /// <param name="accounts">The account repository.</param>
    /// <param name="references">The VAT code and cost center lookup.</param>
    public SaveLedgerAccountCommandValidator(IRepository<LedgerAccount> accounts, ILedgerReferenceLookup references)
    {
        _accounts = accounts;
        _references = references;

        _ = RuleFor(c => c.AccountCode.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The account code field is required.")
            .MaximumLength(LedgerAccount.CodeMaxLength)
            .WithMessage($"The account code field must not be greater than {LedgerAccount.CodeMaxLength} characters.")
            .MustAsync(IsCodeAvailableAsync)
            .WithMessage("The account code has already been taken.")
            .OverridePropertyName("account_code");

        _ = When(c => string.IsNullOrWhiteSpace(c.Name.Value) && string.IsNullOrWhiteSpace(c.AccountName.Value), () =>
            RuleFor(c => c.Name.Value)
                .Must(_ => false)
                .WithMessage("The name field is required when account name is not present.")
                .OverridePropertyName("name"));
        MaxLength(c => c.Name, "name", LedgerAccount.NameMaxLength);
        MaxLength(c => c.AccountName, "account_name", LedgerAccount.NameMaxLength);
        MaxLength(c => c.Description, "description", LedgerAccount.DescriptionMaxLength);
        MaxLength(c => c.AccountClass, "account_class", LedgerAccount.ClassMaxLength);
        MaxLength(c => c.ReconciliationType, "reconciliation_type", LedgerAccount.ReconciliationTypeMaxLength);
        MaxLength(c => c.TemplateCode, "template_code", LedgerAccount.CodeMaxLength);
        MaxLength(c => c.StatutoryCode, "statutory_code", LedgerAccount.CodeMaxLength);

        _ = RuleFor(c => c.AccountType.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The account type field is required.")
            .Must(LedgerAccountTypes.IsValid)
            .WithMessage("The selected account type is invalid.")
            .OverridePropertyName("account_type");
        _ = RuleFor(c => c.NormalBalance.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The normal balance field is required.")
            .Must(NormalBalances.IsValid)
            .WithMessage("The selected normal balance is invalid.")
            .OverridePropertyName("normal_balance");

        _ = When(c => c.Currency.Value is not null, () =>
            RuleFor(c => c.Currency.Value)
                .Length(LedgerAccount.CurrencyLength)
                .WithMessage($"The currency field must be {LedgerAccount.CurrencyLength} characters.")
                .OverridePropertyName("currency"));
        _ = When(c => c.ReportingClass.Value is not null, () =>
            RuleFor(c => c.ReportingClass.Value)
                .Must(ReportingClasses.IsValid)
                .WithMessage("The selected reporting class is invalid.")
                .OverridePropertyName("reporting_class"));
        _ = When(c => c.ParentAccountId.Value is not null, () =>
            RuleFor(c => c.ParentAccountId.Value)
                .MustAsync(ParentExistsAsync)
                .WithMessage("The selected parent account id is invalid.")
                .OverridePropertyName("parent_account_id"));
        _ = When(c => c.VatCodeId.Value is not null, () =>
            RuleFor(c => c.VatCodeId.Value)
                .MustAsync((id, token) => _references.VatCodeExistsAsync(id!.Value, token))
                .WithMessage("The selected vat code id is invalid.")
                .OverridePropertyName("vat_code_id"));
        _ = When(c => c.DefaultCostCenterId.Value is not null, () =>
            RuleFor(c => c.DefaultCostCenterId.Value)
                .MustAsync((id, token) => _references.CostCenterExistsAsync(id!.Value, token))
                .WithMessage("The selected default cost center id is invalid.")
                .OverridePropertyName("default_cost_center_id"));
        _ = When(c => c.AllowedCurrencies.Value is not null, () =>
            RuleFor(c => c.AllowedCurrencies.Value)
                .Custom((currencies, context) => ValidateCurrencies(currencies!, context)));
    }

    private static void ValidateCurrencies(IReadOnlyList<string> currencies, ValidationContext<SaveLedgerAccountCommand> context)
    {
        for (var index = 0; index < currencies.Count; index++)
        {
            var code = currencies[index];
            if (code is not { Length: LedgerAccount.CurrencyLength } || !code.All(char.IsAsciiLetter))
            {
                var key = "allowed_currencies." + index.ToString(CultureInfo.InvariantCulture);
                context.AddFailure(key, $"The {key} field must be {LedgerAccount.CurrencyLength} characters.");
            }
        }
    }

    private void MaxLength(Func<SaveLedgerAccountCommand, Optional<string?>> accessor, string name, int max)
    {
        _ = When(c => accessor(c).Value is not null, () =>
            RuleFor(c => accessor(c).Value)
                .MaximumLength(max)
                .WithMessage($"The {name.Replace('_', ' ')} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.")
                .OverridePropertyName(name));
    }

    private async Task<bool> IsCodeAvailableAsync(SaveLedgerAccountCommand command, string? code, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return true;
        }

        var ignore = command.Id;
        return !await _accounts.AnyAsync(a => a.AccountCode == code && a.Id != ignore, cancellationToken).ConfigureAwait(false);
    }

    private Task<bool> ParentExistsAsync(Guid? parentId, CancellationToken cancellationToken) =>
        _accounts.AnyAsync(a => a.Id == parentId, cancellationToken);
}
