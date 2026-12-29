// <copyright file="StoreCertificateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>Validates <see cref="StoreCertificateCommand"/>.</summary>
public sealed class StoreCertificateCommandValidator : AbstractValidator<StoreCertificateCommand>
{
    private static readonly string[] Extensions = [".pdf", ".jpg", ".jpeg", ".png"];

    /// <summary>Initializes a new instance of the <see cref="StoreCertificateCommandValidator"/> class.</summary>
    /// <param name="options">The association options.</param>
    public StoreCertificateCommandValidator(IOptions<AssociationOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var maximum = options.Value.UploadMaxKilobytes * 1024L;
        _ = RuleFor(x => x.Fields.Kind)
            .Must(kind => string.Equals(kind, AssociationMedicalCertificate.NonCompetitiveKind, StringComparison.Ordinal)
                || string.Equals(kind, AssociationMedicalCertificate.CompetitiveKind, StringComparison.Ordinal))
            .WithMessage("The selected value is invalid.")
            .OverridePropertyName("kind");
        _ = RuleFor(x => x.Fields.DisciplineId).Must(AssociationInput.IsOptionalId).OverridePropertyName("discipline_id");
        _ = RuleFor(x => x.Fields.IssuedOn).Must(AssociationInput.IsOptionalDay).OverridePropertyName("issued_on");
        _ = RuleFor(x => x.Fields.ExpiresOn).Must(value => AssociationInput.Day(value) is not null).WithMessage("A date is required.").OverridePropertyName("expires_on");
        _ = RuleFor(x => x.Fields.Physician).MaximumLength(255).OverridePropertyName("physician");
        _ = RuleFor(x => x.Fields.Notes).MaximumLength(2000).OverridePropertyName("notes");
        _ = RuleFor(x => x.Content)
            .Must(content => content is { Length: > 0 } value && value.Length <= maximum)
            .WithMessage("The file is empty or too large.")
            .When(x => x.Content is not null)
            .OverridePropertyName("file");
        _ = RuleFor(x => x.FileName)
            .Must(name => Extensions.Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase))
            .WithMessage("The file must be a PDF or an image.")
            .When(x => x.Content is not null)
            .OverridePropertyName("file");
    }
}
