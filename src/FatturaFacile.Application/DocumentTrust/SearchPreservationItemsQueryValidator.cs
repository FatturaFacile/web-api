// <copyright file="SearchPreservationItemsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.DocumentTrust;
using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="SearchPreservationItemsQuery"/>.</summary>
public sealed class SearchPreservationItemsQueryValidator : AbstractValidator<SearchPreservationItemsQuery>
{
    private const int Sha256Length = 64;

    /// <summary>Initializes a new instance of the <see cref="SearchPreservationItemsQueryValidator"/> class.</summary>
    public SearchPreservationItemsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.DocumentClass is { } documentClass && !PreservationDocumentClasses.All.Contains(documentClass, StringComparer.Ordinal))
            {
                context.AddFailure("document_class", "The selected document class is invalid.");
            }

            if (query.PackageId == Guid.Empty)
            {
                context.AddFailure("package_id", "The package id field must be a valid UUID.");
            }

            Max(query.Number, "number", 100, context);
            Max(query.Counterpart, "counterpart", 255, context);
            Max(query.VatNumber, "vat_number", 40, context);
            if (query.DateFrom is { } from && query.DateTo is { } to && to < from)
            {
                context.AddFailure("date_to", "The date to field must be a date after or equal to date from.");
            }

            if (query.Sha256 is { } sha256 && sha256.Length != Sha256Length)
            {
                context.AddFailure("sha256", $"The sha256 field must be {Sha256Length} characters.");
            }

            if (query.Grid.PerPage is < 1 or > 100)
            {
                context.AddFailure("per_page", "The per page field must not be greater than 100.");
            }
        });
    }

    private static void Max(string? value, string field, int limit, ValidationContext<SearchPreservationItemsQuery> context)
    {
        if (value is not null && value.Length > limit)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must not be greater than {limit} characters."));
        }
    }
}
