// <copyright file="PrivacyDocumentPdf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Prints a generated data protection document.</summary>
public static class PrivacyDocumentPdf
{
    /// <summary>Renders the document with its warning on top.</summary>
    /// <param name="document">The document.</param>
    /// <param name="fileName">The file name.</param>
    /// <returns>The PDF.</returns>
    public static AssociationFileDto Render(GeneratedPrivacyDocumentDto document, string fileName)
    {
        ArgumentNullException.ThrowIfNull(document);
        List<string> lines = [.. MeetingLetters.Wrap(document.Warning)];
        foreach (var section in document.Sections)
        {
            lines.Add(string.Empty);
            lines.AddRange(MeetingLetters.Wrap(section.Heading));
            lines.AddRange(section.Text.Split('\n').SelectMany(MeetingLetters.Wrap));
        }

        return new AssociationFileDto(SimplePdfWriter.Write(document.Title, lines), "application/pdf", fileName);
    }
}
