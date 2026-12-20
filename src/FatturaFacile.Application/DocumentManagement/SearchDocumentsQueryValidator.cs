// <copyright file="SearchDocumentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.DocumentManagement;
using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="SearchDocumentsQuery"/>.</summary>
public sealed class SearchDocumentsQueryValidator : AbstractValidator<SearchDocumentsQuery>
{
    private static readonly string[] Sources = [DmsSources.Web, DmsSources.Capture, DmsSources.Attachment, DmsSources.Restore, DmsSources.Preservation];

    /// <summary>Initializes a new instance of the <see cref="SearchDocumentsQueryValidator"/> class.</summary>
    /// <param name="targets">The records a document can be linked to.</param>
    public SearchDocumentsQueryValidator(DmsLinkTargets targets)
    {
        ArgumentNullException.ThrowIfNull(targets);
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            DmsUploadRules.MaxLength(query.Q, "q", 200, context);
            DmsUploadRules.MaxLength(query.DocumentType, "document_type", 100, context);
            if (query.LinkableType is { } type && !targets.Supports(type))
            {
                context.AddFailure("linkable_type", "The selected linkable type is invalid.");
            }

            if (query.LinkableId == Guid.Empty)
            {
                context.AddFailure("linkable_id", "The linkable id field must be a valid UUID.");
            }

            if (query.FolderId == Guid.Empty)
            {
                context.AddFailure("folder_id", "The folder id field must be a valid UUID.");
            }

            for (var index = 0; index < (query.Tags?.Count ?? 0); index++)
            {
                DmsUploadRules.MaxLength(query.Tags![index], string.Create(CultureInfo.InvariantCulture, $"tags.{index}"), 100, context);
            }

            if (query.DateFrom is { } from && query.DateTo is { } to && to < from)
            {
                context.AddFailure("date_to", "The date to field must be a date after or equal to date from.");
            }

            if (query.SignatureStatus is { } status && !DmsSignatureStatuses.All.Contains(status, StringComparer.Ordinal))
            {
                context.AddFailure("signature_status", "The selected signature status is invalid.");
            }

            if (query.Source is { } source && !Sources.Contains(source, StringComparer.Ordinal))
            {
                context.AddFailure("source", "The selected source is invalid.");
            }

            if (query.Confidential is { } flag && !DmsFlags.All.Contains(flag, StringComparer.OrdinalIgnoreCase))
            {
                context.AddFailure("confidential", "The confidential field must be true or false.");
            }

            if (query.Grid.PerPage is < 5 or > 100)
            {
                context.AddFailure("per_page", "The per page field must be between 5 and 100.");
            }
        });
    }
}
