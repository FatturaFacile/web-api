// <copyright file="UploadDossierDocumentsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="UploadDossierDocumentsCommand"/>.</summary>
public sealed class UploadDossierDocumentsCommandValidator : AbstractValidator<UploadDossierDocumentsCommand>
{
    /// <summary>The most files one request may carry.</summary>
    public const int MaxFiles = 20;

    /// <summary>Initializes a new instance of the <see cref="UploadDossierDocumentsCommandValidator"/> class.</summary>
    public UploadDossierDocumentsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            DmsUploadRules.MaxLength(command.DocumentType, "document_type", 100, context);
            DmsUploadRules.MaxLength(command.Comment, "comment", 500, context);
            if (command.FolderId == Guid.Empty)
            {
                context.AddFailure("folder_id", "The folder id field must be a valid UUID.");
            }

            if (command.TagIds?.Any(t => t is null || t == Guid.Empty) == true)
            {
                context.AddFailure("tag_ids", "The tag ids field must contain valid UUIDs.");
            }

            if (command.Files is not { Count: > 0 })
            {
                context.AddFailure("files", "The files field is required.");
                return;
            }

            if (command.Files.Count > MaxFiles)
            {
                context.AddFailure("files", string.Create(CultureInfo.InvariantCulture, $"The files field must not have more than {MaxFiles} items."));
                return;
            }

            for (var index = 0; index < command.Files.Count; index++)
            {
                var file = command.Files[index];
                var field = string.Create(CultureInfo.InvariantCulture, $"files.{index}");
                if (file.Content.Length > DmsFileRules.MaxKilobytes * 1024L)
                {
                    context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The file must not be greater than {DmsFileRules.MaxKilobytes} kilobytes."));
                }
                else if (DmsFileRules.ContentTypeOf(file, DmsFileRules.Library) is null)
                {
                    context.AddFailure(field, $"The file must be a file of type: {string.Join(", ", DmsFileRules.Library)}.");
                }
            }
        });
    }
}
