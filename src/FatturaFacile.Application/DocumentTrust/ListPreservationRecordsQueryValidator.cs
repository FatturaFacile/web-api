// <copyright file="ListPreservationRecordsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="ListPreservationRecordsQuery"/>.</summary>
public sealed class ListPreservationRecordsQueryValidator : AbstractValidator<ListPreservationRecordsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPreservationRecordsQueryValidator"/> class.</summary>
    public ListPreservationRecordsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.DocumentId is null)
            {
                context.AddFailure("document_id", "The document id field is required.");
            }
            else if (query.DocumentId == Guid.Empty)
            {
                context.AddFailure("document_id", "The document id field must be a valid UUID.");
            }
        });
    }
}
