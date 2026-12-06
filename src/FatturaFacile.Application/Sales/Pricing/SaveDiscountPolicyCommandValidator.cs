// <copyright file="SaveDiscountPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// Validates <see cref="SaveDiscountPolicyCommand"/> with the rules of Laravel "StoreDiscountPolicyRequest".
/// </summary>
public sealed class SaveDiscountPolicyCommandValidator : AbstractValidator<SaveDiscountPolicyCommand>
{
    /// <summary>
    /// The maximum number of rules of a policy.
    /// </summary>
    public const int MaxRules = 200;

    private readonly IRepository<DiscountPolicy> _policies;
    private readonly IRepository<Contact> _contacts;
    private readonly IProductLookup _products;
    private readonly ITenantProvider _tenants;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveDiscountPolicyCommandValidator"/> class.
    /// </summary>
    /// <param name="policies">The discount policy repository.</param>
    /// <param name="contacts">The contact repository.</param>
    /// <param name="products">The product lookup.</param>
    /// <param name="tenants">The tenant provider.</param>
    public SaveDiscountPolicyCommandValidator(
        IRepository<DiscountPolicy> policies,
        IRepository<Contact> contacts,
        IProductLookup products,
        ITenantProvider tenants)
    {
        _policies = policies;
        _contacts = contacts;
        _products = products;
        _tenants = tenants;

        _ = When(c => c.Id is null || c.Code.HasValue, () =>
            RuleFor(c => c.Code.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The code field is required.")
                .MaximumLength(DiscountPolicy.CodeMaxLength)
                .WithMessage("The code field must not be greater than 50 characters.")
                .MustAsync(IsCodeAvailableAsync)
                .WithMessage("The code has already been taken.")
                .OverridePropertyName("code"));

        _ = When(c => c.Id is null || c.Name.HasValue, () =>
            RuleFor(c => c.Name.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The name field is required.")
                .MaximumLength(DiscountPolicy.NameMaxLength)
                .WithMessage("The name field must not be greater than 255 characters.")
                .OverridePropertyName("name"));

        _ = When(c => c.Id is null || c.DiscountType.HasValue, () =>
            RuleFor(c => c.DiscountType.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The discount type field is required.")
                .Must(DiscountTypes.IsValid)
                .WithMessage("The selected discount type is invalid.")
                .OverridePropertyName("discount_type"));

        _ = When(c => c.Id is null || c.Value.HasValue, () =>
            RuleFor(c => c.Value.Value)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("The value field is required.")
                .Must(value => value >= 0)
                .WithMessage("The value field must be at least 0.")
                .Must(value => value <= DiscountPolicy.MaxValue)
                .WithMessage("The value field must not be greater than 999999999.")
                .Must(value => HasAtMostDecimals(value!.Value, 4))
                .WithMessage("The value field must have 0-4 decimal places.")
                .OverridePropertyName("value"));

        _ = When(c => c.MinOrderAmount.Value is not null, () =>
            RuleFor(c => c.MinOrderAmount.Value)
                .Cascade(CascadeMode.Stop)
                .Must(value => value >= 0)
                .WithMessage("The min order amount field must be at least 0.")
                .Must(value => HasAtMostDecimals(value!.Value, 2))
                .WithMessage("The min order amount field must have 0-2 decimal places.")
                .OverridePropertyName("min_order_amount"));

        _ = When(c => c.MinQuantity.Value is not null, () =>
            RuleFor(c => c.MinQuantity.Value)
                .Cascade(CascadeMode.Stop)
                .Must(value => value >= 0)
                .WithMessage("The min quantity field must be at least 0.")
                .Must(value => HasAtMostDecimals(value!.Value, 4))
                .WithMessage("The min quantity field must have 0-4 decimal places.")
                .OverridePropertyName("min_quantity"));

        _ = When(c => c.ValidTo.Value is not null, () =>
            RuleFor(c => c.ValidTo.Value)
                .Must((command, validTo) => command.ValidFrom.Value is { } validFrom && validTo >= validFrom)
                .WithMessage("The valid to field must be a date after or equal to valid from.")
                .OverridePropertyName("valid_to"));

        _ = When(c => c.Priority.Value is not null, () =>
            RuleFor(c => c.Priority.Value)
                .InclusiveBetween(0, DiscountPolicy.MaxPriority)
                .WithMessage("The priority field must be between 0 and 100000.")
                .OverridePropertyName("priority"));

        _ = When(c => c.ContactId.Value is not null, () =>
            RuleFor(c => c.ContactId.Value)
                .MustAsync(async (contact, cancellationToken) => await _contacts.AnyAsync(c => c.Id == contact, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected contact id is invalid.")
                .OverridePropertyName("contact_id"));

        _ = When(c => c.Rules.Value is not null, () =>
        {
            _ = RuleFor(c => c.Rules.Value)
                .Must(rules => rules!.Count <= MaxRules)
                .WithMessage("The rules field must not have more than 200 items.")
                .OverridePropertyName("rules");
            _ = RuleFor(c => c.Rules.Value).CustomAsync(ValidateRulesAsync);
        });
    }

    private static bool HasAtMostDecimals(decimal value, int decimals) => decimal.Round(value, decimals, MidpointRounding.AwayFromZero) == value;

    private static void AddIfOutside(ValidationContext<SaveDiscountPolicyCommand> context, string key, string field, decimal? value, decimal maximum, int decimals)
    {
        if (value is not { } number)
        {
            return;
        }

        if (number < 0)
        {
            context.AddFailure(key + "." + field, $"The {key}.{field} field must be at least 0.");
        }
        else if (number > maximum)
        {
            context.AddFailure(key + "." + field, $"The {key}.{field} field must not be greater than {maximum.ToString("0.##", CultureInfo.InvariantCulture)}.");
        }
        else if (!HasAtMostDecimals(number, decimals))
        {
            context.AddFailure(key + "." + field, $"The {key}.{field} field must have 0-{decimals.ToString(CultureInfo.InvariantCulture)} decimal places.");
        }
    }

    private async Task<bool> IsCodeAvailableAsync(SaveDiscountPolicyCommand command, string? code, CancellationToken cancellationToken)
    {
        var tenant = _tenants.TenantId;
        var ignore = command.Id;
        return !await _policies.AnyAsync(p => p.TenantId == tenant && p.Code == code && p.Id != ignore, cancellationToken).ConfigureAwait(false);
    }

    private async Task ValidateRulesAsync(IReadOnlyList<DiscountPolicyRuleInput>? rules, ValidationContext<SaveDiscountPolicyCommand> context, CancellationToken cancellationToken)
    {
        for (var index = 0; index < rules!.Count; index++)
        {
            var key = "rules." + index.ToString(CultureInfo.InvariantCulture);
            var rule = rules[index];
            if (rule.ProductId is { } productId && !await _products.ExistsAsync(productId, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(key + ".product_id", $"The selected {key}.product_id is invalid.");
            }

            if (rule.CustomerGroupId is not null)
            {
                context.AddFailure(key + ".customer_group_id", $"The selected {key}.customer_group_id is invalid.");
            }

            if (rule.ContactId is { } contactId && !await _contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(key + ".contact_id", $"The selected {key}.contact_id is invalid.");
            }

            AddIfOutside(context, key, "min_threshold", rule.MinThreshold, decimal.MaxValue, 2);
            AddIfOutside(context, key, "discount_percent", rule.DiscountPercent, 100m, 2);
            AddIfOutside(context, key, "discount_fixed_amount", rule.DiscountFixedAmount, decimal.MaxValue, 2);
        }
    }
}
