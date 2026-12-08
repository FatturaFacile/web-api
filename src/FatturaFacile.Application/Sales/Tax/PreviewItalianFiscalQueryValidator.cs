// <copyright file="PreviewItalianFiscalQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.Fiscal;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// Validates <see cref="PreviewItalianFiscalQuery"/>.
/// </summary>
public sealed class PreviewItalianFiscalQueryValidator : AbstractValidator<PreviewItalianFiscalQuery>
{
    private const int DescriptionMaxLength = 1000;

    private static readonly string[] Payabilities = ["I", "D", "S"];

    /// <summary>Initializes a new instance of the <see cref="PreviewItalianFiscalQueryValidator"/> class.</summary>
    /// <param name="contacts">The contacts of the tenant.</param>
    public PreviewItalianFiscalQueryValidator(IRepository<Contact> contacts)
    {
        _ = RuleFor(q => q.ContactId)
            .NotNull().When(q => q.ContactRequired).WithMessage("The contact id field is required when enasarco is present.")
            .OverridePropertyName("contact_id");
        _ = RuleFor(q => q.ContactId)
            .MustAsync((id, token) => contacts.AnyAsync(c => c.Id == id!.Value, token)).When(q => q.ContactId is not null)
            .WithMessage("The selected contact id is invalid.")
            .OverridePropertyName("contact_id");
        _ = RuleFor(q => q.VatPayability)
            .Must(v => Payabilities.Contains(v, StringComparer.Ordinal)).When(q => q.VatPayability is not null)
            .WithMessage("The selected vat payability is invalid.")
            .OverridePropertyName("vat_payability");
        _ = RuleFor(q => q.Items)
            .Must(items => items is { Count: > 0 }).WithMessage("The items field is required.")
            .OverridePropertyName("items");
        _ = RuleFor(q => q).Custom(CheckItems);
        _ = RuleFor(q => q).Custom(CheckFund);
        _ = RuleFor(q => q).Custom(CheckWithholding);
        _ = RuleFor(q => q).Custom(CheckEnasarco);
    }

    private static void CheckItems(PreviewItalianFiscalQuery query, ValidationContext<PreviewItalianFiscalQuery> context)
    {
        var items = query.Items ?? [];
        for (var index = 0; index < items.Count; index++)
        {
            var item = items[index];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"items.{index}.");
            if (item.Description is { Length: > DescriptionMaxLength })
            {
                context.AddFailure(prefix + "description", "The description field must not be greater than 1000 characters.");
            }

            if (item.Quantity is not > 0m)
            {
                context.AddFailure(prefix + "quantity", item.Quantity is null ? "The quantity field is required." : "The quantity field must be greater than 0.");
            }

            if (item.UnitPrice is not >= 0m)
            {
                context.AddFailure(prefix + "unit_price", item.UnitPrice is null ? "The unit price field is required." : "The unit price field must be at least 0.");
            }

            if (item.TaxRate is null)
            {
                context.AddFailure(prefix + "tax_rate", "The tax rate field is required.");
            }

            Percentage(context, prefix + "tax_rate", item.TaxRate);
            Percentage(context, prefix + "discount_percentage", item.DiscountPercentage);
            Choice(context, prefix + "natura", item.Nature, ItalianFiscalCatalog.NatureCodes);
        }
    }

    private static void CheckFund(PreviewItalianFiscalQuery query, ValidationContext<PreviewItalianFiscalQuery> context)
    {
        if (query.Fund.Value is not { } fund)
        {
            return;
        }

        Required(context, "fund.type", fund.Type);
        Required(context, "fund.percent", fund.Percent);
        Choice(context, "fund.type", fund.Type, ItalianFiscalCatalog.FundTypes);
        Percentage(context, "fund.percent", fund.Percent);
        Percentage(context, "fund.vat_rate", fund.VatRate);
        Choice(context, "fund.natura", fund.Nature, ItalianFiscalCatalog.NatureCodes);
    }

    private static void CheckWithholding(PreviewItalianFiscalQuery query, ValidationContext<PreviewItalianFiscalQuery> context)
    {
        if (query.Withholding.Value is not { } withholding)
        {
            return;
        }

        Required(context, "withholding.type", withholding.Type);
        Required(context, "withholding.reason", withholding.Reason);
        Required(context, "withholding.rate", withholding.Rate);
        Choice(context, "withholding.type", withholding.Type, ItalianFiscalCatalog.WithholdingTypes);
        Choice(context, "withholding.reason", withholding.Reason, ItalianFiscalCatalog.WithholdingReasons);
        Percentage(context, "withholding.rate", withholding.Rate);
        Percentage(context, "withholding.taxable_percent", withholding.TaxablePercent);
    }

    private static void CheckEnasarco(PreviewItalianFiscalQuery query, ValidationContext<PreviewItalianFiscalQuery> context)
    {
        if (query.Enasarco.Value is not { } enasarco)
        {
            return;
        }

        Percentage(context, "enasarco.rate", enasarco.Rate);
        Choice(context, "enasarco.reason", enasarco.Reason, ItalianFiscalCatalog.WithholdingReasons);
    }

    private static void Required(ValidationContext<PreviewItalianFiscalQuery> context, string field, object? value)
    {
        if (value is null)
        {
            context.AddFailure(field, $"The {field} field is required.");
        }
    }

    private static void Percentage(ValidationContext<PreviewItalianFiscalQuery> context, string field, decimal? value)
    {
        if (value is < 0m or > 100m)
        {
            context.AddFailure(field, $"The {field} field must be between 0 and 100.");
        }
    }

    private static void Choice(ValidationContext<PreviewItalianFiscalQuery> context, string field, string? value, IReadOnlyList<string> allowed)
    {
        if (value is not null && !allowed.Contains(value, StringComparer.Ordinal))
        {
            context.AddFailure(field, $"The selected {field} is invalid.");
        }
    }
}
