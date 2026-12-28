// <copyright file="EnrolmentFormMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Enrolment;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Maps enrolment forms and their documents.</summary>
public static class EnrolmentFormMapping
{
    /// <summary>Maps a form.</summary>
    /// <param name="form">The form.</param>
    /// <returns>The view.</returns>
    public static EnrolmentFormDto ToDto(AssociationEnrolmentForm form)
    {
        ArgumentNullException.ThrowIfNull(form);
        return new EnrolmentFormDto(
            form.Id,
            form.Title,
            form.Description,
            form.PublicToken,
            form.YearId,
            form.MembershipTypeId,
            form.ApprovalMode,
            form.IsActive,
            form.OpensAt,
            form.ClosesAt,
            EnrolmentFormRules.Fields(form),
            form.CreatedAt);
    }

    /// <summary>Maps a document.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The view.</returns>
    public static EnrolmentFormDocumentDto ToDto(AssociationEnrolmentFormDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return new EnrolmentFormDocumentDto(document.Id, document.FormId, document.Title, document.Mode, document.OriginalName, document.SortOrder);
    }

    /// <summary>Maps documents in their order.</summary>
    /// <param name="documents">The documents.</param>
    /// <returns>The views.</returns>
    public static IReadOnlyList<EnrolmentFormDocumentDto> ToDtos(IEnumerable<AssociationEnrolmentFormDocument> documents) =>
        [.. documents.OrderBy(d => d.SortOrder).ThenBy(d => d.Id).Select(ToDto)];
}
