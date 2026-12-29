// <copyright file="MemberDocumentMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Shapes a document of a person.</summary>
public static class MemberDocumentMapping
{
    /// <summary>Shapes a document.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The shaped record.</returns>
    public static MemberDocumentDto ToDto(AssociationMemberDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return new MemberDocumentDto(
            document.Id,
            document.MemberId,
            document.Title,
            document.Category,
            document.OriginalName,
            document.MimeType,
            document.Size,
            document.ExpiresOn,
            document.VisibleToMember,
            document.UploadedBy,
            document.CreatedAt);
    }
}
