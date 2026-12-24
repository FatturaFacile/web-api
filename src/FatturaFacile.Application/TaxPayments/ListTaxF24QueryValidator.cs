// <copyright file="ListTaxF24QueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="ListTaxF24Query"/>.</summary>
public sealed class ListTaxF24QueryValidator : AbstractValidator<ListTaxF24Query>
{
    /// <summary>Initializes a new instance of the <see cref="ListTaxF24QueryValidator"/> class.</summary>
    public ListTaxF24QueryValidator()
    {
        _ = RuleFor(q => q).Custom(Validate);
    }

    private static void Validate(ListTaxF24Query query, ValidationContext<ListTaxF24Query> context)
    {
        TaxPaymentChecks.OneOf(context, "status", query.Status, TaxF24Statuses.All);
        TaxPaymentChecks.OneOf(context, "transmission_channel", query.TransmissionChannel, TaxTransmissionChannels.All);
        var from = Date(context, "from", query.From);
        var to = Date(context, "to", query.To);
        if (to < from)
        {
            context.AddFailure("to", "The to field must be a date after or equal to from.");
        }
    }

    private static DateOnly? Date(ValidationContext<ListTaxF24Query> context, string field, string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        if (DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return date;
        }

        context.AddFailure(field, $"The {field} field must match the format Y-m-d.");
        return null;
    }
}
