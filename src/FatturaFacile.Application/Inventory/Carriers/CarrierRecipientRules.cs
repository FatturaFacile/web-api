// <copyright file="CarrierRecipientRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net.Mail;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// The rules of the recipient of a parcel, shared by the rate quote and the booking of a shipment.
/// </summary>
public static class CarrierRecipientRules
{
    /// <summary>
    /// Checks the fields of a recipient and adds a failure for each rule it breaks.
    /// </summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="recipient">The recipient.</param>
    /// <param name="context">The validation context.</param>
    public static void Check<T>(CarrierRecipient recipient, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        ArgumentNullException.ThrowIfNull(context);
        Text(context, "recipient.name", recipient.Name, 150, required: true);
        Text(context, "recipient.address", recipient.Address, 255, required: true);
        Text(context, "recipient.city", recipient.City, 100, required: true);
        Text(context, "recipient.postal_code", recipient.PostalCode, 20, required: true);
        if (string.IsNullOrEmpty(recipient.Country))
        {
            context.AddFailure("recipient.country", "The recipient.country field is required.");
        }
        else if (recipient.Country.Length != 2)
        {
            context.AddFailure("recipient.country", "The recipient.country field must be 2 characters.");
        }

        Text(context, "recipient.phone", recipient.Phone, 50, required: false);
        if (!string.IsNullOrEmpty(recipient.Email) && !IsEmail(recipient.Email))
        {
            context.AddFailure("recipient.email", "The recipient.email field must be a valid email address.");
        }
    }

    private static void Text<T>(ValidationContext<T> context, string name, string? value, int max, bool required)
    {
        if (string.IsNullOrEmpty(value))
        {
            if (required)
            {
                context.AddFailure(name, $"The {name} field is required.");
            }
        }
        else if (value.Length > max)
        {
            context.AddFailure(name, $"The {name} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static bool IsEmail(string value) =>
        MailAddress.TryCreate(value, out var address) && string.Equals(address.Address, value, StringComparison.Ordinal) && address.Host.Contains('.', StringComparison.Ordinal);
}
