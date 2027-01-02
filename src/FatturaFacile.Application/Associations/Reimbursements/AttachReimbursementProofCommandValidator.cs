// <copyright file="AttachReimbursementProofCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>The rules of an uploaded proof.</summary>
public sealed class AttachReimbursementProofCommandValidator : AbstractValidator<AttachReimbursementProofCommand>
{
    private static readonly string[] Extensions = [".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx", ".odt", ".xlsx", ".ods", ".txt"];

    /// <summary>Initializes a new instance of the <see cref="AttachReimbursementProofCommandValidator"/> class.</summary>
    /// <param name="options">The options of the module.</param>
    public AttachReimbursementProofCommandValidator(IOptions<AssociationOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var maximum = options.Value.UploadMaxKilobytes * 1024L;
        _ = RuleFor(x => x.Content)
            .Must(content => content is { Length: > 0 } && content.Value.Length <= maximum)
            .WithMessage("The file is missing, empty or too large.")
            .OverridePropertyName("file");
        _ = RuleFor(x => x.FileName)
            .Must(name => Extensions.Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase))
            .WithMessage("The type of the file is not accepted.")
            .When(x => x.Content is not null)
            .OverridePropertyName("file");
    }
}
