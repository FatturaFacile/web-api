// <copyright file="ProcessingRegisterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>The register of the processing activities in force (Article 30 of Regulation (EU) 2016/679).</summary>
/// <param name="Title">The title.</param>
/// <param name="Controller">The controller.</param>
/// <param name="Dpo">The data protection officer.</param>
/// <param name="Headers">The column titles.</param>
/// <param name="Rows">One row per activity.</param>
/// <param name="Warning">The warning that comes with every template.</param>
/// <param name="Template">Always true.</param>
/// <param name="RequiresProfessionalValidation">Always true: a professional validates it.</param>
public sealed record ProcessingRegisterDto(
    string Title,
    PrivacyControllerIdentityDto Controller,
    PrivacyControllerIdentityDto? Dpo,
    IReadOnlyList<string> Headers,
    IReadOnlyList<IReadOnlyList<string>> Rows,
    string Warning,
    bool Template = true,
    bool RequiresProfessionalValidation = true);
