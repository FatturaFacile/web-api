// <copyright file="ListArubaTransmissionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FluentValidation;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Validates <see cref="ListArubaTransmissionsQuery"/>.</summary>
public sealed class ListArubaTransmissionsQueryValidator : AbstractValidator<ListArubaTransmissionsQuery>
{
    private const int MaxSearch = 100;
    private const int MaxPerPage = 100;
    private static readonly string[] Flags = ["1", "0", "true", "false"];

    /// <summary>Initializes a new instance of the <see cref="ListArubaTransmissionsQueryValidator"/> class.</summary>
    public ListArubaTransmissionsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.Status is { } status && !ArubaInvoiceStatuses.All.Contains(status, StringComparer.Ordinal))
            {
                context.AddFailure("status", "The selected status is invalid.");
            }

            if (query.Search is { Length: > MaxSearch })
            {
                context.AddFailure("search", "The search field must not be greater than 100 characters.");
            }

            if (query.Imported is { } imported && !Flags.Contains(imported, StringComparer.OrdinalIgnoreCase))
            {
                context.AddFailure("imported", "The imported field must be true or false.");
            }

            if (query.Grid.PerPage is < 1 or > MaxPerPage)
            {
                context.AddFailure("per_page", "The per page field must be between 1 and 100.");
            }
        });
    }
}
