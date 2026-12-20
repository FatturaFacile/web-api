// <copyright file="ListPreservationBatchesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;
using FluentValidation;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Validates <see cref="ListPreservationBatchesQuery"/>.</summary>
public sealed class ListPreservationBatchesQueryValidator : AbstractValidator<ListPreservationBatchesQuery>
{
    /// <summary>The longest search text.</summary>
    public const int MaxSearchLength = 100;

    /// <summary>Initializes a new instance of the <see cref="ListPreservationBatchesQueryValidator"/> class.</summary>
    public ListPreservationBatchesQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.Status is { } status && !PreservationBatchStatuses.All.Contains(status, StringComparer.Ordinal))
            {
                context.AddFailure("status", "The selected status is invalid.");
            }

            if (query.Jurisdiction is { } jurisdiction && !PreservationJurisdictions.All.Contains(jurisdiction, StringComparer.Ordinal))
            {
                context.AddFailure("jurisdiction", "The selected jurisdiction is invalid.");
            }

            if (query.DocumentCategory is { } category && !PreservationDocumentClasses.All.Contains(category, StringComparer.Ordinal))
            {
                context.AddFailure("document_category", "The selected document category is invalid.");
            }

            if (query.Search is { Length: > MaxSearchLength })
            {
                context.AddFailure("search", $"The search field must not be greater than {MaxSearchLength} characters.");
            }

            if (query.Grid.PerPage is < 1 or > 100)
            {
                context.AddFailure("per_page", "The per page field must not be greater than 100.");
            }
        });
    }
}
