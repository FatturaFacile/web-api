// <copyright file="EnrolmentFormDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>A document of an enrolment form.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="FormId">The form.</param>
/// <param name="Title">The title.</param>
/// <param name="Mode">required, optional or download_only.</param>
/// <param name="OriginalName">The name of the attached file.</param>
/// <param name="SortOrder">The position.</param>
public sealed record EnrolmentFormDocumentDto(
    Guid Id,
    Guid FormId,
    string Title,
    string Mode,
    string? OriginalName,
    int SortOrder);
