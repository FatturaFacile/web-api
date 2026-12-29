// <copyright file="AddStaffMemberDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Validates <see cref="AddStaffMemberDocumentCommand"/>.</summary>
public sealed class AddStaffMemberDocumentCommandValidator : AbstractValidator<AddStaffMemberDocumentCommand>
{
    private static readonly string[] Extensions = [".pdf", ".jpg", ".jpeg", ".png"];

    /// <summary>Initializes a new instance of the <see cref="AddStaffMemberDocumentCommandValidator"/> class.</summary>
    /// <param name="options">The association options.</param>
    public AddStaffMemberDocumentCommandValidator(IOptions<AssociationOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var maximum = options.Value.UploadMaxKilobytes * 1024L;
        _ = RuleFor(x => x.Fields.Title).NotEmpty().MaximumLength(255).OverridePropertyName("title");
        _ = RuleFor(x => x.Fields.Category).MaximumLength(50).OverridePropertyName("category");
        _ = RuleFor(x => x.Fields.ExpiresOn).Must(AssociationInput.IsOptionalDay).OverridePropertyName("expires_on");
        _ = RuleFor(x => x.Content)
            .Must(content => content is { Length: > 0 } value && value.Length <= maximum)
            .WithMessage("The file is missing, empty or too large.")
            .OverridePropertyName("file");
        _ = RuleFor(x => x.FileName)
            .Must(name => Extensions.Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase))
            .WithMessage("The file must be a PDF or an image.")
            .When(x => x.Content is not null)
            .OverridePropertyName("file");
    }
}
