// <copyright file="SavePriceListCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Validates <see cref="SavePriceListCommand"/> with the rules of Laravel "StorePriceListRequest".
/// </summary>
public sealed class SavePriceListCommandValidator : AbstractValidator<SavePriceListCommand>
{
    private readonly IRepository<PriceList> _priceLists;
    private readonly ITenantProvider _tenants;
    private readonly IProductLookup _products;
    private readonly PriceListLoopGuard _loopGuard;
    private readonly ITranslator _translator;

    /// <summary>
    /// Initializes a new instance of the <see cref="SavePriceListCommandValidator"/> class.
    /// </summary>
    /// <param name="priceLists">The price list repository.</param>
    /// <param name="tenants">The tenant provider.</param>
    /// <param name="products">The product lookup.</param>
    /// <param name="loopGuard">The parent loop guard.</param>
    /// <param name="translator">The translator.</param>
    public SavePriceListCommandValidator(
        IRepository<PriceList> priceLists,
        ITenantProvider tenants,
        IProductLookup products,
        PriceListLoopGuard loopGuard,
        ITranslator translator)
    {
        _priceLists = priceLists;
        _tenants = tenants;
        _products = products;
        _loopGuard = loopGuard;
        _translator = translator;

        _ = When(c => c.Id is null || c.Name.HasValue, () =>
            RuleFor(c => c.Name.Value)
                .NotEmpty()
                .MaximumLength(PriceList.NameMaxLength)
                .MustAsync(IsNameAvailableAsync)
                .WithMessage("The name has already been taken.")
                .OverridePropertyName("name"));

        _ = When(c => c.Id is null || c.Currency.HasValue, () =>
            RuleFor(c => c.Currency.Value)
                .NotEmpty()
                .Length(3)
                .OverridePropertyName("currency"));

        _ = When(c => c.ValidTo.Value is not null, () =>
            RuleFor(c => c.ValidTo.Value)
                .Must((command, validTo) => command.ValidFrom.Value is { } validFrom && validTo!.Value.Date >= validFrom.Date)
                .WithMessage("The valid to field must be a date after or equal to valid from.")
                .OverridePropertyName("valid_to"));

        _ = When(c => c.ParentPriceListId.Value is not null, () =>
        {
            _ = RuleFor(c => c.ParentPriceListId.Value)
                .MustAsync(async (parent, cancellationToken) =>
                    await _priceLists.AnyAsync(list => list.Id == parent, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected parent price list id is invalid.")
                .OverridePropertyName("parent_price_list_id");
            _ = RuleFor(c => c.ParentPriceListId.Value).CustomAsync(CheckLoopAsync);
        });

        _ = When(c => c.PriceAdjustmentPercent.Value is not null, () =>
            RuleFor(c => c.PriceAdjustmentPercent.Value)
                .InclusiveBetween(PriceList.MinAdjustmentPercent, PriceList.MaxAdjustmentPercent)
                .OverridePropertyName("price_adjustment_percent"));

        _ = When(c => c.Code.Value is not null, () =>
            RuleFor(c => c.Code.Value)
                .MaximumLength(PriceList.CodeMaxLength)
                .MustAsync(IsCodeAvailableAsync)
                .WithMessage("The code has already been taken.")
                .OverridePropertyName("code"));

        _ = When(c => c.Channel.Value is not null, () =>
            RuleFor(c => c.Channel.Value)
                .Must(PriceListChannels.IsValid)
                .WithMessage("The selected channel is invalid.")
                .OverridePropertyName("channel"));

        _ = When(c => c.RoundingMode.Value is not null, () =>
            RuleFor(c => c.RoundingMode.Value)
                .Must(PriceRoundingModes.IsValid)
                .WithMessage("The selected rounding mode is invalid.")
                .OverridePropertyName("rounding_mode"));

        _ = When(c => c.Priority.Value is not null, () =>
            RuleFor(c => c.Priority.Value)
                .InclusiveBetween(PriceList.MinPriority, PriceList.MaxPriority)
                .OverridePropertyName("priority"));

        _ = When(c => c.Items.Value is not null, () =>
            RuleFor(c => c.Items.Value).CustomAsync(ValidateItemsAsync));
    }

    private static void AddRequired(ValidationContext<SavePriceListCommand> context, string key, string field) =>
        context.AddFailure($"{key}.{field}", $"The {key}.{field} field is required.");

    private async Task<bool> IsNameAvailableAsync(SavePriceListCommand command, string? name, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return true;
        }

        var tenant = _tenants.TenantId;
        var ignore = command.Id;
        return !await _priceLists.AnyAsync(l => l.TenantId == tenant && l.Name == name && l.Id != ignore, cancellationToken).ConfigureAwait(false);
    }

    private async Task<bool> IsCodeAvailableAsync(SavePriceListCommand command, string? code, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return true;
        }

        var tenant = _tenants.TenantId;
        var ignore = command.Id;
        return !await _priceLists.AnyAsync(l => l.TenantId == tenant && l.Code == code && l.Id != ignore, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckLoopAsync(Guid? parent, ValidationContext<SavePriceListCommand> context, CancellationToken cancellationToken)
    {
        if (context.InstanceToValidate.Id is not { } id || parent is not { } parentId)
        {
            return;
        }

        if (await _loopGuard.WouldLoopAsync(id, parentId, cancellationToken).ConfigureAwait(false))
        {
            var message = await _translator.TranslateAsync("catalog.validation.price_list_loop", locale: null, parameters: null, cancellationToken).ConfigureAwait(false)
                ?? "The selected parent price list would create a loop.";
            context.AddFailure("parent_price_list_id", message);
        }
    }

    private async Task ValidateItemsAsync(IReadOnlyList<PriceListItemInput>? items, ValidationContext<SavePriceListCommand> context, CancellationToken cancellationToken)
    {
        for (var index = 0; index < items!.Count; index++)
        {
            var key = "items." + index.ToString(CultureInfo.InvariantCulture);
            var item = items[index];
            if (item.ProductId is not { } productId)
            {
                AddRequired(context, key, "product_id");
            }
            else if (!await _products.ExistsAsync(productId, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(key + ".product_id", $"The selected {key}.product_id is invalid.");
            }

            if (item.Price is null)
            {
                AddRequired(context, key, "price");
            }
            else if (item.Price < 0)
            {
                context.AddFailure(key + ".price", $"The {key}.price field must be at least 0.");
            }

            if (item.MinQuantity <= 0)
            {
                context.AddFailure(key + ".min_quantity", $"The {key}.min_quantity field must be greater than 0.");
            }

            if (item.MaxQuantity <= 0)
            {
                context.AddFailure(key + ".max_quantity", $"The {key}.max_quantity field must be greater than 0.");
            }

            if (item.DiscountCascade is not null
                && (item.DiscountCascade.Length > DiscountModes.CascadeMaxLength || !DiscountModes.IsValidCascade(item.DiscountCascade)))
            {
                context.AddFailure(key + ".discount_cascade", $"The {key}.discount_cascade field format is invalid.");
            }

            if (item.DiscountMode is not null && !DiscountModes.IsValid(item.DiscountMode))
            {
                context.AddFailure(key + ".discount_mode", $"The selected {key}.discount_mode is invalid.");
            }

            if (item.ValidTo is { } validTo && (item.ValidFrom is not { } validFrom || validTo.Date < validFrom.Date))
            {
                context.AddFailure(key + ".valid_to", $"The {key}.valid_to field must be a date after or equal to {key}.valid_from.");
            }
        }
    }
}
