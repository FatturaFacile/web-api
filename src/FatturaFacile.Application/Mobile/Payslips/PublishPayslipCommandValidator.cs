// <copyright file="PublishPayslipCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FluentValidation;

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// Validates <see cref="PublishPayslipCommand"/>.
/// </summary>
public sealed class PublishPayslipCommandValidator : AbstractValidator<PublishPayslipCommand>
{
    /// <summary>The largest file, 10240 kilobytes as in Laravel.</summary>
    public const long MaxFileBytes = 10240L * 1024;

    private static readonly string[] Countries = ["IT", "CH"];

    private static readonly byte[] PdfMagic = [(byte)'%', (byte)'P', (byte)'D', (byte)'F', (byte)'-'];

    /// <summary>Initializes a new instance of the <see cref="PublishPayslipCommandValidator"/> class.</summary>
    public PublishPayslipCommandValidator()
    {
        _ = RuleFor(c => c.UserId)
            .NotNull()
            .WithMessage("The user id field is required.")
            .OverridePropertyName("user_id");
        _ = RuleFor(c => c.DocumentType)
            .NotEmpty()
            .WithMessage("The document type field is required.")
            .OverridePropertyName("document_type");
        _ = RuleFor(c => c.DocumentType)
            .Must(value => PayslipDocumentTypes.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected document type is invalid.")
            .When(c => !string.IsNullOrEmpty(c.DocumentType))
            .OverridePropertyName("document_type");
        _ = RuleFor(c => c.PeriodYear)
            .NotNull()
            .WithMessage("The period year field is required.")
            .OverridePropertyName("period_year");
        _ = RuleFor(c => c.PeriodYear)
            .InclusiveBetween(2000, 2100)
            .WithMessage("The period year field must be between 2000 and 2100.")
            .When(c => c.PeriodYear is not null)
            .OverridePropertyName("period_year");
        _ = RuleFor(c => c.PeriodMonth)
            .InclusiveBetween(1, 12)
            .WithMessage("The period month field must be between 1 and 12.")
            .When(c => c.PeriodMonth is not null)
            .OverridePropertyName("period_month");
        _ = RuleFor(c => c.Title)
            .NotEmpty()
            .WithMessage("The title field is required.");
        _ = RuleFor(c => c.Title)
            .MaximumLength(PayslipDocument.TitleMaxLength)
            .WithMessage("The title field must not be greater than 191 characters.");
        _ = RuleFor(c => c.Country)
            .Must(value => Countries.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected country is invalid.")
            .When(c => c.Country is not null);
        _ = RuleFor(c => c.FileLength)
            .NotNull()
            .WithMessage("The file field is required.")
            .OverridePropertyName("file");
        _ = RuleFor(c => c.FileLength)
            .LessThanOrEqualTo(MaxFileBytes)
            .WithMessage("The file field must not be greater than 10240 kilobytes.")
            .When(c => c.FileLength is not null)
            .OverridePropertyName("file");
        _ = RuleFor(c => c.File)
            .Must(file => file is { } bytes && bytes.Span.StartsWith(PdfMagic))
            .WithMessage("The file field must be a file of type: pdf.")
            .When(c => c.FileLength <= MaxFileBytes)
            .OverridePropertyName("file");
    }
}
