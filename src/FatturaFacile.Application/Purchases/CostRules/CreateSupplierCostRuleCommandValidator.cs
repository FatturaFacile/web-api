// <copyright file="CreateSupplierCostRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Purchases.CostRules;

/// <summary>
/// Validates <see cref="CreateSupplierCostRuleCommand"/> with the inline rules of Laravel "SupplierCostRuleController::store".
/// </summary>
public sealed class CreateSupplierCostRuleCommandValidator : AbstractValidator<CreateSupplierCostRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateSupplierCostRuleCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contact repository.</param>
    /// <param name="accounts">The chart of accounts lookup.</param>
    public CreateSupplierCostRuleCommandValidator(IRepository<Contact> contacts, IChartAccountLookup accounts)
    {
        _ = RuleFor(c => c.SupplierId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The supplier id field is required.")
            .MustAsync((id, cancellationToken) => contacts.AnyAsync(contact => contact.Id == id, cancellationToken))
            .WithMessage("The selected supplier id is invalid.")
            .OverridePropertyName("supplier_id");
        _ = RuleFor(c => c.Keyword)
            .MinimumLength(SupplierCostRule.KeywordMinLength)
            .WithMessage("The keyword field must be at least 2 characters.")
            .MaximumLength(SupplierCostRule.KeywordMaxLength)
            .WithMessage("The keyword field must not be greater than 100 characters.")
            .When(c => !string.IsNullOrWhiteSpace(c.Keyword));
        _ = RuleFor(c => c.CostAccountId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The cost account id field is required.")
            .MustAsync((id, cancellationToken) => accounts.ExistsAsync(id!.Value, cancellationToken))
            .WithMessage("The selected cost account id is invalid.")
            .OverridePropertyName("cost_account_id");
    }
}
