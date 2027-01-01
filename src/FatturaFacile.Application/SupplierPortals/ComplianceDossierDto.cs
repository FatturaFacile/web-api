// <copyright file="ComplianceDossierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The compliance dossier of a supplier.</summary>
/// <param name="Supplier">The supplier.</param>
/// <param name="Summary">The numbers.</param>
/// <param name="Overrides">The active overrides.</param>
/// <param name="Rows">The required documents.</param>
public sealed record ComplianceDossierDto(ComplianceSupplierDto Supplier, ComplianceSummaryDto Summary, IReadOnlyList<ComplianceOverrideDto> Overrides, IReadOnlyList<DossierRowDto> Rows);
