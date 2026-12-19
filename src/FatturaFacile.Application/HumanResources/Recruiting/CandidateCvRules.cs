// <copyright file="CandidateCvRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The rules of the CV a candidate uploads.</summary>
public static class CandidateCvRules
{
    /// <summary>The largest CV, in kilobytes.</summary>
    public const int MaximumKilobytes = 5120;

    private static readonly string[] Extensions = ["pdf", "doc", "docx"];

    /// <summary>Gets the media type of a CV, checked against its extension and its first bytes.</summary>
    /// <param name="file">The upload.</param>
    /// <returns>The media type, or <see langword="null"/> when the file is not a pdf, doc or docx.</returns>
    public static string? ContentTypeOf(EmployeeDocumentUpload file)
    {
        ArgumentNullException.ThrowIfNull(file);
        return Extensions.Contains(DocumentFileRules.ExtensionOf(file.FileName), StringComparer.Ordinal) ? DocumentFileRules.ContentTypeOf(file) : null;
    }
}
