// <copyright file="ComplianceCatalogueEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A standard template and whether the company already requires it.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="NameKey">The dictionary key of the name.</param>
/// <param name="DescriptionKey">The dictionary key of the description.</param>
/// <param name="Country">The country.</param>
/// <param name="IsMandatory">Whether it is mandatory.</param>
/// <param name="RequiresExpiry">Whether it expires.</param>
/// <param name="ValidityDays">The usual validity.</param>
/// <param name="AlertDays">The warning period.</param>
/// <param name="AlertThresholds">The reminder steps.</param>
/// <param name="Criticality">BLOCKING or WARNING.</param>
/// <param name="LegalReference">The legal reference.</param>
/// <param name="IssuingAuthority">Who issues it.</param>
/// <param name="Exists">Whether the company has it.</param>
/// <param name="RequirementId">The company's requirement.</param>
public sealed record ComplianceCatalogueEntryDto(string Code, string Name, string? NameKey, string? DescriptionKey, string? Country, bool IsMandatory, bool RequiresExpiry, int? ValidityDays, int AlertDays, IReadOnlyList<int> AlertThresholds, string Criticality, string LegalReference, string IssuingAuthority, bool Exists, Guid? RequirementId);
