// <copyright file="FindArubaRemoteInvoicesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Validates <see cref="FindArubaRemoteInvoicesQuery"/>.</summary>
public sealed class FindArubaRemoteInvoicesQueryValidator : AbstractValidator<FindArubaRemoteInvoicesQuery>
{
    private const int CountryLength = 2;
    private const int MaxCode = 30;
    private const int MaxDocumentType = 10;
    private const int MaxSize = 100;

    /// <summary>Initializes a new instance of the <see cref="FindArubaRemoteInvoicesQueryValidator"/> class.</summary>
    public FindArubaRemoteInvoicesQueryValidator()
    {
        _ = RuleFor(q => q.Search).Custom((search, context) =>
        {
            if (search.CreationStartDate is null)
            {
                context.AddFailure("creation_start_date", "The creation start date field is required.");
            }

            if (search.CreationEndDate is null)
            {
                context.AddFailure("creation_end_date", "The creation end date field is required.");
            }
            else if (search.CreationStartDate is { } start && search.CreationEndDate < start)
            {
                context.AddFailure("creation_end_date", "The creation end date field must be a date after or equal to creation start date.");
            }

            if (search.Page is < 1)
            {
                context.AddFailure("page", "The page field must be at least 1.");
            }

            if (search.Size is < 1 or > MaxSize)
            {
                context.AddFailure("size", "The size field must be between 1 and 100.");
            }

            Length(context, "sender_country", search.SenderCountry, CountryLength, exact: true);
            Length(context, "receiver_country", search.ReceiverCountry, CountryLength, exact: true);
            Length(context, "sender_vatcode", search.SenderVatCode, MaxCode, exact: false);
            Length(context, "sender_fiscalcode", search.SenderFiscalCode, MaxCode, exact: false);
            Length(context, "receiver_vatcode", search.ReceiverVatCode, MaxCode, exact: false);
            Length(context, "receiver_fiscalcode", search.ReceiverFiscalCode, MaxCode, exact: false);
            Length(context, "status", search.Status, MaxCode, exact: false);
            Length(context, "document_type", search.DocumentType, MaxDocumentType, exact: false);
        });
    }

    private static void Length(ValidationContext<FindArubaRemoteInvoicesQuery> context, string field, string? value, int limit, bool exact)
    {
        var label = field.Replace('_', ' ');
        if (value is null)
        {
            return;
        }

        if (exact && value.Length != limit)
        {
            context.AddFailure(field, $"The {label} field must be {limit.ToString(CultureInfo.InvariantCulture)} characters.");
        }
        else if (!exact && value.Length > limit)
        {
            context.AddFailure(field, $"The {label} field must not be greater than {limit.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }
}
