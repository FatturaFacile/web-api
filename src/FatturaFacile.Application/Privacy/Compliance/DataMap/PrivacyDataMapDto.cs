// <copyright file="PrivacyDataMapDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.DataMap;

/// <summary>
/// The map of the personal data held by the company (record of processing support, GDPR art. 30).
/// </summary>
/// <param name="Tables">The registered tables.</param>
/// <param name="LinkedRecords">The tables that reference a subject.</param>
/// <param name="Exemptions">The tables without personal data of natural persons, with the reason.</param>
/// <param name="UnregisteredTables">The tables with personal-looking columns that are not registered; <see langword="null"/> unless a scan was requested.</param>
/// <param name="GeneratedAt">When the map was built.</param>
public sealed record PrivacyDataMapDto(
    IReadOnlyList<PrivacyDataMapTableDto> Tables,
    IReadOnlyList<PrivacyDataMapLinkedRecordDto> LinkedRecords,
    IReadOnlyDictionary<string, string> Exemptions,
    IReadOnlyDictionary<string, IReadOnlyList<string>>? UnregisteredTables,
    DateTime GeneratedAt);
