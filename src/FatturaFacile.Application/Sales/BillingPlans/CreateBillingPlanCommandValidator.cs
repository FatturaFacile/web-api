// <copyright file="CreateBillingPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Validates <see cref="CreateBillingPlanCommand"/> (Laravel "StoreBillingPlanRequest").
/// </summary>
public sealed class CreateBillingPlanCommandValidator : AbstractValidator<CreateBillingPlanCommand>
{
    /// <summary>
    /// The maximum number of items of a plan.
    /// </summary>
    public const int MaxItems = 100;

    private const decimal MaxPercentage = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateBillingPlanCommandValidator"/> class.
    /// </summary>
    /// <param name="orders">The order repository (scoped to the active tenant).</param>
    public CreateBillingPlanCommandValidator(IRepository<SalesOrder> orders)
    {
        _ = RuleFor(c => c.SalesOrderId.Value)
            .NotNull()
            .WithMessage("The sales order id field is required.")
            .OverridePropertyName("sales_order_id");
        _ = RuleFor(c => c.SalesOrderId.Value)
            .MustAsync(async (id, token) => await orders.AnyAsync(o => o.Id == id!.Value, token).ConfigureAwait(false))
            .WithMessage("The selected sales order id is invalid.")
            .When(c => c.SalesOrderId.Value is not null)
            .OverridePropertyName("sales_order_id");
        _ = RuleFor(c => c.Items.Value)
            .NotNull()
            .WithMessage("The items field is required.")
            .OverridePropertyName("items");
        _ = RuleFor(c => c.Items.Value)
            .Must(items => items!.Count >= 1)
            .WithMessage("The items field must have at least 1 items.")
            .Must(items => items!.Count <= MaxItems)
            .WithMessage("The items field must not have more than 100 items.")
            .When(c => c.Items.Value is not null)
            .OverridePropertyName("items");
        _ = RuleFor(c => c.Items.Value)
            .Custom(CheckItems)
            .When(c => c.Items.Value is not null);
    }

    private static void CheckItems(IReadOnlyList<BillingPlanItemInput>? items, ValidationContext<CreateBillingPlanCommand> context)
    {
        for (var index = 0; index < items!.Count; index++)
        {
            var item = items[index];
            var key = "items." + index.ToString(CultureInfo.InvariantCulture);
            if (string.IsNullOrWhiteSpace(item.Name.Value))
            {
                context.AddFailure(key + ".name", $"The items.{index.ToString(CultureInfo.InvariantCulture)}.name field is required.");
            }
            else if (item.Name.Value.Trim().Length > BillingScheduleItem.NameMaxLength)
            {
                context.AddFailure(key + ".name", $"The items.{index.ToString(CultureInfo.InvariantCulture)}.name field must not be greater than 150 characters.");
            }

            CheckShare(item, key, index, context);
            if (item.TargetDate.Value is null)
            {
                context.AddFailure(key + ".target_date", $"The items.{index.ToString(CultureInfo.InvariantCulture)}.target date field is required.");
            }
        }
    }

    private static void CheckShare(BillingPlanItemInput item, string key, int index, ValidationContext<CreateBillingPlanCommand> context)
    {
        var position = index.ToString(CultureInfo.InvariantCulture);
        if (item.Percentage.Value is null && item.Amount.Value is null)
        {
            context.AddFailure(key + ".percentage", $"The items.{position}.percentage field is required when items.{position}.amount is not present.");
            context.AddFailure(key + ".amount", $"The items.{position}.amount field is required when items.{position}.percentage is not present.");
        }

        if (item.Percentage.Value is { } percentage)
        {
            if (percentage <= 0m)
            {
                context.AddFailure(key + ".percentage", $"The items.{position}.percentage field must be greater than 0.");
            }
            else if (percentage > MaxPercentage)
            {
                context.AddFailure(key + ".percentage", $"The items.{position}.percentage field must not be greater than 100.");
            }
        }

        if (item.Amount.Value is { } amount)
        {
            if (decimal.Round(amount, 2, MidpointRounding.AwayFromZero) != amount)
            {
                context.AddFailure(key + ".amount", $"The items.{position}.amount field must have no more than 2 decimal places.");
            }

            if (amount <= 0m)
            {
                context.AddFailure(key + ".amount", $"The items.{position}.amount field must be greater than 0.");
            }
        }
    }
}
