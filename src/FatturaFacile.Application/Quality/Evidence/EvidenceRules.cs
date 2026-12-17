// <copyright file="EvidenceRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>The rules of an upload.</summary>
public static class EvidenceRules
{
    /// <summary>The longest caption.</summary>
    public const int MaxCaption = 255;

    /// <summary>Checks a file and its caption.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="file">The file.</param>
    /// <param name="caption">The caption.</param>
    public static void Check(ICollection<ValidationFailure> failures, EvidenceFile? file, string? caption)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (caption is { Length: > MaxCaption })
        {
            ContractRules.Add(failures, "caption", "The caption field must not be greater than 255 characters.");
        }

        if (file is null || file.Content.Length == 0)
        {
            ContractRules.Add(failures, "file", "The file field is required.");
        }
        else if (file.Content.Length > EvidenceFormats.MaxBytes)
        {
            ContractRules.Add(failures, "file", "The file field must not be greater than 10240 kilobytes.");
        }
        else if (EvidenceFormats.MimeTypeOf(file.FileName) is not { } type || !EvidenceFormats.Matches(type, file.Content.Span))
        {
            ContractRules.Add(failures, "file", "The file field must be a file of type: jpg, jpeg, png, webp, pdf, doc, docx, xls, xlsx, ppt, pptx, txt, csv.");
        }
    }
}
