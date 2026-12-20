// <copyright file="ListDossierDocumentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="ListDossierDocumentsQuery"/>.</summary>
public sealed class ListDossierDocumentsQueryValidator : AbstractValidator<ListDossierDocumentsQuery>
{
    private static readonly string[] Sources = [DmsSources.Web, DmsSources.Capture, DmsSources.Attachment, DmsSources.Restore, DmsSources.Preservation];

    /// <summary>Initializes a new instance of the <see cref="ListDossierDocumentsQueryValidator"/> class.</summary>
    public ListDossierDocumentsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            DmsUploadRules.MaxLength(query.Q, "q", 200, context);
            DmsUploadRules.MaxLength(query.DocumentType, "document_type", 100, context);
            if (query.FolderId == Guid.Empty)
            {
                context.AddFailure("folder_id", "The folder id field must be a valid UUID.");
            }

            if (query.Source is { } source && !Sources.Contains(source, StringComparer.Ordinal))
            {
                context.AddFailure("source", "The selected source is invalid.");
            }

            if (query.Confidential is { } flag && !DmsFlags.All.Contains(flag, StringComparer.OrdinalIgnoreCase))
            {
                context.AddFailure("confidential", "The confidential field must be true or false.");
            }

            if (query.DateFrom is { } from && query.DateTo is { } to && to < from)
            {
                context.AddFailure("date_to", "The date to field must be a date after or equal to date from.");
            }
        });
    }
}
