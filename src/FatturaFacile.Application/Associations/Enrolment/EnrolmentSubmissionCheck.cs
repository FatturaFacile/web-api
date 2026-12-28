// <copyright file="EnrolmentSubmissionCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Associations;
using FluentValidation.Results;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>Checks the extra fields and the files of an application against the configuration of its form.</summary>
public static class EnrolmentSubmissionCheck
{
    private static readonly string[] Booleans = ["0", "1", "true", "false"];

    /// <summary>Recognises the accepted file types by their content.</summary>
    /// <param name="content">The content.</param>
    /// <returns>The extension and MIME type, or <see langword="null"/> for any other content.</returns>
    public static (string Extension, string MimeType)? Recognise(ReadOnlySpan<byte> content)
    {
        if (content.StartsWith("%PDF"u8))
        {
            return ("pdf", "application/pdf");
        }

        if (content.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47]))
        {
            return ("png", "image/png");
        }

        return content.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]) ? ("jpg", "image/jpeg") : null;
    }

    /// <summary>Collects the failures of an application.</summary>
    /// <param name="command">The application.</param>
    /// <param name="fields">The extra fields of the form.</param>
    /// <param name="documents">The documents of the form.</param>
    /// <param name="maxKilobytes">The largest file.</param>
    /// <returns>The failures.</returns>
    public static IReadOnlyList<ValidationFailure> Check(
        SubmitEnrolmentCommand command,
        IReadOnlyList<EnrolmentFieldDefinition> fields,
        IReadOnlyList<AssociationEnrolmentFormDocument> documents,
        int maxKilobytes)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(documents);

        List<ValidationFailure> failures = [];
        foreach (var field in fields)
        {
            var name = $"extra.{field.Code}";
            var value = command.Extra.GetValueOrDefault(field.Code);
            if (string.IsNullOrWhiteSpace(value))
            {
                if (field.Required)
                {
                    failures.Add(new ValidationFailure(name, "This field is required."));
                }
            }
            else if (!IsValid(field, value))
            {
                failures.Add(new ValidationFailure(name, "This value is not valid."));
            }
        }

        foreach (var document in documents.Where(d => !string.Equals(d.Mode, AssociationEnrolmentFormDocument.DownloadOnlyMode, StringComparison.Ordinal)))
        {
            var name = $"documents.{document.Id}";
            var upload = command.Uploads.FirstOrDefault(u => u.FormDocumentId == document.Id);
            if (upload is null)
            {
                if (string.Equals(document.Mode, AssociationEnrolmentFormDocument.RequiredMode, StringComparison.Ordinal))
                {
                    failures.Add(new ValidationFailure(name, "This document is required."));
                }
            }
            else if (upload.Content.Length > maxKilobytes * 1024L || Recognise(upload.Content.Span) is null)
            {
                failures.Add(new ValidationFailure(name, "The file must be a PDF, JPEG or PNG within the size limit."));
            }
        }

        return failures;
    }

    private static bool IsValid(EnrolmentFieldDefinition field, string value) => field.Type switch
    {
        "number" => decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out _),
        "date" => DateOnly.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out _),
        "boolean" => Booleans.Contains(value, StringComparer.Ordinal),
        "select" => field.Options?.Contains(value, StringComparer.Ordinal) == true,
        _ => true,
    };
}
