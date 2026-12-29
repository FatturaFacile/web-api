// <copyright file="AddMeetingAttachmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Validates <see cref="AddMeetingAttachmentCommand"/>.</summary>
public sealed class AddMeetingAttachmentCommandValidator : AbstractValidator<AddMeetingAttachmentCommand>
{
    private static readonly string[] Extensions = [".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx", ".odt", ".xlsx", ".ods", ".txt"];

    /// <summary>Initializes a new instance of the <see cref="AddMeetingAttachmentCommandValidator"/> class.</summary>
    /// <param name="options">The association options.</param>
    public AddMeetingAttachmentCommandValidator(IOptions<AssociationOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var maximum = options.Value.UploadMaxKilobytes * 1024L;
        _ = RuleFor(x => x.Content)
            .Must(content => content is { Length: > 0 } value && value.Length <= maximum)
            .WithMessage("The file is missing, empty or too large.")
            .OverridePropertyName("file");
        _ = RuleFor(x => x.FileName)
            .Must(name => Extensions.Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase))
            .WithMessage("The file must be a PDF, image, office or text document.")
            .When(x => x.Content is not null)
            .OverridePropertyName("file");
    }
}
