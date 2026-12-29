// <copyright file="GeneratedPrivacyDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>A generated data protection document. It is a template a professional has to validate.</summary>
/// <param name="Title">The title.</param>
/// <param name="Sections">The sections.</param>
/// <param name="Warning">The warning that comes with every template.</param>
/// <param name="Template">Always true.</param>
/// <param name="RequiresProfessionalValidation">Always true: a professional validates it.</param>
public sealed record GeneratedPrivacyDocumentDto(
    string Title,
    IReadOnlyList<PrivacyDocumentSectionDto> Sections,
    string Warning,
    bool Template = true,
    bool RequiresProfessionalValidation = true);
