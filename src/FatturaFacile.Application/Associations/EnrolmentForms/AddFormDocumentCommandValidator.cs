// <copyright file="AddFormDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Validates <see cref="AddFormDocumentCommand"/>.</summary>
public sealed class AddFormDocumentCommandValidator : AbstractValidator<AddFormDocumentCommand>
{
    private static readonly string[] Modes =
        [AssociationEnrolmentFormDocument.RequiredMode, AssociationEnrolmentFormDocument.OptionalMode, AssociationEnrolmentFormDocument.DownloadOnlyMode];

    private static readonly string[] Extensions = [".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png"];

    /// <summary>Initializes a new instance of the <see cref="AddFormDocumentCommandValidator"/> class.</summary>
    /// <param name="options">The association options.</param>
    public AddFormDocumentCommandValidator(IOptions<AssociationOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var maximum = options.Value.UploadMaxKilobytes * 1024L;
        _ = RuleFor(x => x.Title).NotEmpty().MaximumLength(255).OverridePropertyName("title");
        _ = RuleFor(x => x.Mode).Must(v => Modes.Contains(v, StringComparer.Ordinal)).OverridePropertyName("mode");
        _ = RuleFor(x => x.SortOrder).InclusiveBetween(0, 1000).OverridePropertyName("sort_order");
        _ = RuleFor(x => x.Content)
            .NotNull()
            .When(x => string.Equals(x.Mode, AssociationEnrolmentFormDocument.DownloadOnlyMode, StringComparison.Ordinal))
            .OverridePropertyName("file");
        _ = RuleFor(x => x.Content)
            .Must(content => content!.Value.Length > 0 && content.Value.Length <= maximum)
            .WithMessage("The file is empty or too large.")
            .When(x => x.Content is not null)
            .OverridePropertyName("file");
        _ = RuleFor(x => x.FileName)
            .Must(name => Extensions.Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase))
            .WithMessage("The file must be a PDF, Word, JPEG or PNG document.")
            .When(x => x.Content is not null)
            .OverridePropertyName("file");
    }
}
