// <copyright file="DossierRequirementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A requirement as a line of the dossier shows it.</summary>
/// <param name="Id">The requirement.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="NameKey">The dictionary key of the name.</param>
/// <param name="DescriptionKey">The dictionary key of the description.</param>
/// <param name="Country">The country.</param>
/// <param name="Criticality">BLOCKING or WARNING.</param>
/// <param name="IsMandatory">Whether it is mandatory.</param>
/// <param name="RequiresExpiry">Whether it expires.</param>
/// <param name="LegalReference">The legal reference.</param>
/// <param name="IssuingAuthority">Who issues it.</param>
/// <param name="AlertSteps">The reminder steps.</param>
public sealed record DossierRequirementDto(Guid Id, string Code, string Name, string? NameKey, string? DescriptionKey, string? Country, string Criticality, bool IsMandatory, bool RequiresExpiry, string? LegalReference, string? IssuingAuthority, IReadOnlyList<int> AlertSteps);
