// <copyright file="CreateDropshipmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Validates the request that places the supplier order of a dropship sales order (Laravel "CreateDropshipmentRequest").
/// </summary>
public sealed class CreateDropshipmentCommandValidator : AbstractValidator<CreateDropshipmentCommand>
{
    private const string AddressKey = "delivery_address.";

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateDropshipmentCommandValidator"/> class.
    /// </summary>
    public CreateDropshipmentCommandValidator()
    {
        _ = RuleFor(c => c.Input).Custom((input, context) =>
        {
            FulfilmentValidation.RequiredId(input.SalesOrderId, "sales_order_id", context);
            FulfilmentValidation.RequiredId(input.SupplierId, "supplier_id", context);
            DropshipValidation.ExactLength(input.Currency, 3, "currency", context);
            DropshipValidation.GreaterThanZero(input.ExchangeRate, "exchange_rate", context);
            FulfilmentValidation.OptionalText(input.Notes, "notes", 2000, context);
            CheckAddress(input.DeliveryAddress, context);
            CheckLines(input.Lines, context);
        });
    }

    private static void CheckAddress(DropshipAddressInput? input, ValidationContext<CreateDropshipmentCommand> context)
    {
        if (input is null)
        {
            context.AddFailure("delivery_address", "The delivery address field is required.");
            foreach (var field in new[] { "street", "postal_code", "city", "country_code" })
            {
                context.AddFailure(AddressKey + field, $"The delivery address.{field.Replace('_', ' ')} field is required.");
            }

            return;
        }

        FulfilmentValidation.OptionalText(input.Name, AddressKey + "name", 190, context);
        FulfilmentValidation.RequiredText(input.Street, AddressKey + "street", 190, context);
        FulfilmentValidation.OptionalText(input.HouseNumber, AddressKey + "house_number", 20, context);
        FulfilmentValidation.RequiredText(input.PostalCode, AddressKey + "postal_code", 20, context);
        FulfilmentValidation.RequiredText(input.City, AddressKey + "city", 120, context);
        FulfilmentValidation.OptionalText(input.Region, AddressKey + "region", 60, context);
        FulfilmentValidation.RequiredText(input.CountryCode, AddressKey + "country_code", int.MaxValue, context);
        DropshipValidation.ExactLength(input.CountryCode, 2, AddressKey + "country_code", context);
        FulfilmentValidation.OptionalText(input.Phone, AddressKey + "phone", 40, context);
        FulfilmentValidation.OptionalText(input.Email, AddressKey + "email", 190, context);
        DropshipValidation.Email(input.Email, AddressKey + "email", context);
        FulfilmentValidation.OptionalText(input.DeliveryNotes, AddressKey + "delivery_notes", 1000, context);
    }

    private static void CheckLines(IReadOnlyList<DropshipLineInput>? items, ValidationContext<CreateDropshipmentCommand> context)
    {
        for (var index = 0; index < (items?.Count ?? 0); index++)
        {
            var line = items![index];
            FulfilmentValidation.RequiredId(line.SalesOrderItemId, FulfilmentValidation.LineField(index, "sales_order_item_id"), context);
            DropshipValidation.AtLeast(line.UnitPrice, 0m, FulfilmentValidation.LineField(index, "unit_price"), context);
            FulfilmentValidation.OptionalText(line.Uom, FulfilmentValidation.LineField(index, "uom"), 20, context);
            FulfilmentValidation.OptionalText(line.BaseUom, FulfilmentValidation.LineField(index, "base_uom"), 20, context);
            DropshipValidation.GreaterThanZero(line.UomConversionFactor, FulfilmentValidation.LineField(index, "uom_conversion_factor"), context);
            var cascade = line.DiscountCascade ?? [];
            for (var step = 0; step < cascade.Count; step++)
            {
                DropshipValidation.Percent(cascade[step], FulfilmentValidation.LineField(index, "discount_cascade") + "." + step.ToString(CultureInfo.InvariantCulture), context);
            }
        }
    }
}
