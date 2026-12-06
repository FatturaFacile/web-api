// <copyright file="SubjectDossierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// The portable, machine-readable dossier of a data subject (GDPR art. 15 and 20, nLPD art. 25 and 28).
/// </summary>
/// <param name="Schema">The schema identifier.</param>
/// <param name="Regulations">The regulations the export answers.</param>
/// <param name="ExportedAt">When the dossier was produced.</param>
/// <param name="SubjectType">The kind of subject.</param>
/// <param name="SubjectId">The subject.</param>
/// <param name="PersonalData">The personal data.</param>
/// <param name="CommercialRecords">The commercial records.</param>
public sealed record SubjectDossierDto(
    string Schema,
    IReadOnlyList<string> Regulations,
    DateTime ExportedAt,
    string SubjectType,
    Guid SubjectId,
    SubjectDossierPersonalDataDto PersonalData,
    SubjectDossierCommercialRecordsDto CommercialRecords);
