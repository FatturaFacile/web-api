// <copyright file="StoreCustomsDossierDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Validates <see cref="StoreCustomsDossierDocumentCommand"/>.</summary>
public sealed class StoreCustomsDossierDocumentCommandValidator : AbstractValidator<StoreCustomsDossierDocumentCommand>
{
    private static readonly string[] Extensions = [".pdf", ".xml", ".jpg", ".jpeg", ".png", ".eml", ".msg", ".txt", ".xlsx", ".docx"];

    private static readonly string[] Kinds = ["invoice", "delivery_note", "loading_list", "email", "other"];

    /// <summary>Initializes a new instance of the <see cref="StoreCustomsDossierDocumentCommandValidator"/> class.</summary>
    public StoreCustomsDossierDocumentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.FileName) || command.Content.IsEmpty)
            {
                CustomsChecks.Required(context, "file");
            }
            else if (command.Content.Length > StoreCustomsDossierDocumentCommand.MaxBytes)
            {
                context.AddFailure("file", "The file must not be greater than 20480 kilobytes.");
            }
            else if (!Extensions.Contains(Path.GetExtension(command.FileName), StringComparer.OrdinalIgnoreCase))
            {
                context.AddFailure("file", "The file type is not accepted.");
            }

            if (string.IsNullOrWhiteSpace(command.DocumentKind))
            {
                CustomsChecks.Required(context, "document_kind");
            }
            else if (!Kinds.Contains(command.DocumentKind, StringComparer.Ordinal))
            {
                context.AddFailure("document_kind", "The selected document kind is invalid.");
            }
        });
    }
}
