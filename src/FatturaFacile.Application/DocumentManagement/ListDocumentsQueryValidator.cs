// <copyright file="ListDocumentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="ListDocumentsQuery"/>.</summary>
public sealed class ListDocumentsQueryValidator : AbstractValidator<ListDocumentsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListDocumentsQueryValidator"/> class.</summary>
    public ListDocumentsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.FolderId == Guid.Empty)
            {
                context.AddFailure("folder_id", "The folder id field must be a valid UUID.");
            }

            if (query.Status is { } status && !DmsDocumentStatuses.All.Contains(status, StringComparer.Ordinal))
            {
                context.AddFailure("status", "The selected status is invalid.");
            }

            if (query.CheckedOut is { } flag && !DmsFlags.All.Contains(flag, StringComparer.OrdinalIgnoreCase))
            {
                context.AddFailure("checked_out", "The checked out field must be true or false.");
            }

            if (query.MetadataValue is not null && string.IsNullOrEmpty(query.MetadataKey))
            {
                context.AddFailure("metadata_key", "The metadata key field is required when metadata value is present.");
            }
        });
    }
}
