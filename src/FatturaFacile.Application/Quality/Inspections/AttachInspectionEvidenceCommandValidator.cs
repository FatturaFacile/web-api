// <copyright file="AttachInspectionEvidenceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Quality.Evidence;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Validates <see cref="AttachInspectionEvidenceCommand"/>.</summary>
public sealed class AttachInspectionEvidenceCommandValidator : AbstractValidator<AttachInspectionEvidenceCommand>
{
    private static readonly string[] Extensions = ["jpg", "jpeg", "png", "webp", "pdf", "doc", "docx", "xls", "xlsx"];

    /// <summary>Initializes a new instance of the <see cref="AttachInspectionEvidenceCommandValidator"/> class.</summary>
    public AttachInspectionEvidenceCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "parameter_id", command.ParameterId, Presence.Required);
            ContractRules.WholeNumber(failures, "sample_index", command.SampleIndex, Presence.Optional, 1);
            ContractRules.Text(failures, "note", command.Note, Presence.Optional, 500);
            if (command.File is not { Content.Length: > 0 } file)
            {
                ContractRules.Add(failures, "file", "The file field is required.");
            }
            else if (file.Content.Length > EvidenceFormats.MaxBytes)
            {
                ContractRules.Add(failures, "file", "The file field must not be greater than 10240 kilobytes.");
            }
            else if (!Extensions.Contains(EvidenceFormats.Extension(file.FileName), StringComparer.Ordinal)
                || !EvidenceFormats.Matches(EvidenceFormats.MimeTypeOf(file.FileName)!, file.Content.Span))
            {
                ContractRules.Add(failures, "file", "The file field must be a file of type: jpg, jpeg, png, webp, pdf, doc, docx, xls, xlsx.");
            }
        });
    }
}
