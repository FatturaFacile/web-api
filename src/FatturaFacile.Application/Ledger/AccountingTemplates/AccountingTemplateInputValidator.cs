// <copyright file="AccountingTemplateInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// The rules the preview and the posting of a template share (Laravel "PreviewAccountingTemplateRequest"): the amount, the tax
/// rate, the accounts bound to the parameters and the cost center.
/// </summary>
/// <typeparam name="T">The command or query type.</typeparam>
public abstract class AccountingTemplateInputValidator<T> : AbstractValidator<T>
    where T : IAccountingTemplateInput
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AccountingTemplateInputValidator{T}"/> class.
    /// </summary>
    /// <param name="references">The lookup of the cost centers.</param>
    protected AccountingTemplateInputValidator(ILedgerReferenceLookup references)
    {
        ArgumentNullException.ThrowIfNull(references);
        _ = RuleFor(c => c.Amount)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The amount field is required.")
            .GreaterThan(0m)
            .WithMessage("The amount field must be greater than 0.")
            .OverridePropertyName("amount");
        _ = When(c => c.TaxRate is not null, () =>
            RuleFor(c => c.TaxRate)
                .InclusiveBetween(0m, 100m)
                .WithMessage("The tax rate field must be between 0 and 100.")
                .OverridePropertyName("tax_rate"));
        _ = When(c => c.Accounts is not null, () =>
            RuleFor(c => c.Accounts)
                .Custom((accounts, context) => ValidateAccounts(accounts!, context)));
        _ = When(c => c.CostCenterId is not null, () =>
            RuleFor(c => c.CostCenterId)
                .MustAsync((id, token) => references.CostCenterExistsAsync(id!.Value, token))
                .WithMessage("The selected cost center id is invalid.")
                .OverridePropertyName("cost_center_id"));
    }

    private static void ValidateAccounts(IReadOnlyDictionary<string, string?> accounts, ValidationContext<T> context)
    {
        foreach (var (key, value) in accounts)
        {
            if (value is { Length: > AccountingTemplateRules.LineAccountMaxLength })
            {
                var name = "accounts." + key;
                context.AddFailure(name, string.Format(CultureInfo.InvariantCulture, "The {0} field must not be greater than {1} characters.", name, AccountingTemplateRules.LineAccountMaxLength));
            }
        }
    }
}
