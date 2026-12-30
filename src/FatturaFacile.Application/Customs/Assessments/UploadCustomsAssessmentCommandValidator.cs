// <copyright file="UploadCustomsAssessmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Validates <see cref="UploadCustomsAssessmentCommand"/>.</summary>
public sealed class UploadCustomsAssessmentCommandValidator : AbstractValidator<UploadCustomsAssessmentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UploadCustomsAssessmentCommandValidator"/> class.</summary>
    public UploadCustomsAssessmentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Xml.Length == 0)
            {
                CustomsChecks.Required(context, "xml");
            }
            else if (command.Xml.Length > UploadCustomsAssessmentCommand.MaxXmlBytes)
            {
                context.AddFailure("xml", "The xml field must not be greater than 4096 kilobytes.");
            }

            if (command.Pdf is { } pdf && pdf.Length > UploadCustomsAssessmentCommand.MaxPdfBytes)
            {
                context.AddFailure("pdf", "The pdf field must not be greater than 20480 kilobytes.");
            }
            else if (command.Pdf is { } content && !content.Span.StartsWith("%PDF"u8))
            {
                context.AddFailure("pdf", "The pdf field must be a file of type: pdf.");
            }
        });
    }
}
