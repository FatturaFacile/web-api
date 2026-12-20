// <copyright file="ListPreservationPackagesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="ListPreservationPackagesQuery"/>.</summary>
public sealed class ListPreservationPackagesQueryValidator : AbstractValidator<ListPreservationPackagesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPreservationPackagesQueryValidator"/> class.</summary>
    public ListPreservationPackagesQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.DocumentClass is { } documentClass && !PreservationDocumentClasses.All.Contains(documentClass, StringComparer.Ordinal))
            {
                context.AddFailure("document_class", "The selected document class is invalid.");
            }

            if (query.Status is { } status && status is not (PreservationPackageStatuses.Open or PreservationPackageStatuses.Closed))
            {
                context.AddFailure("status", "The selected status is invalid.");
            }

            if (query.Grid.PerPage is < 1 or > 100)
            {
                context.AddFailure("per_page", "The per page field must not be greater than 100.");
            }
        });
    }
}
