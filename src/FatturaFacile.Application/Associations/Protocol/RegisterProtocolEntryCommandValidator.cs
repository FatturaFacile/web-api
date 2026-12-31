// <copyright file="RegisterProtocolEntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.Protocol;

/// <summary>Validates <see cref="RegisterProtocolEntryCommand"/>.</summary>
public sealed class RegisterProtocolEntryCommandValidator : AbstractValidator<RegisterProtocolEntryCommand>
{
    private static readonly string[] Directions = ["incoming", "outgoing", "internal"];

    private static readonly string[] Extensions = [".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx", ".odt", ".eml", ".msg", ".txt"];

    /// <summary>Initializes a new instance of the <see cref="RegisterProtocolEntryCommandValidator"/> class.</summary>
    /// <param name="options">The upload limits.</param>
    public RegisterProtocolEntryCommandValidator(IOptions<AssociationOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var maximum = options.Value.UploadMaxKilobytes * 1024L;
        _ = RuleFor(x => x.Direction).NotEmpty().Must(direction => Directions.Contains(direction, StringComparer.Ordinal)).WithMessage("The selected direction is invalid.");
        _ = RuleFor(x => x.RegisteredOn).Must(AssociationInput.IsOptionalDay).WithMessage("The date is not valid.");
        _ = RuleFor(x => x.DocumentDate).Must(AssociationInput.IsOptionalDay).WithMessage("The date is not valid.");
        _ = RuleFor(x => x.Correspondent).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.Subject).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.Category).MaximumLength(100);
        _ = RuleFor(x => x.MeetingId).Must(AssociationInput.IsOptionalId).WithMessage("The selected value does not exist.");
        _ = RuleFor(x => x.Content)
            .Must(content => content is null || (content.Value.Length > 0 && content.Value.Length <= maximum))
            .WithMessage("The file is missing, empty or too large.")
            .OverridePropertyName("file");
        _ = RuleFor(x => x.FileName)
            .Must(name => Extensions.Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase))
            .WithMessage("The type of the file is not accepted.")
            .When(x => x.Content is not null)
            .OverridePropertyName("file");
    }
}
