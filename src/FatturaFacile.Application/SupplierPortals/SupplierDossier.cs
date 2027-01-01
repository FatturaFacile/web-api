// <copyright file="SupplierDossier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The dossier of a supplier as computed for the screens and the gates.</summary>
/// <param name="Country">The country the requirements come from.</param>
/// <param name="Summary">The numbers.</param>
/// <param name="Overrides">The active overrides, the one ending first at the head.</param>
/// <param name="Rows">The required documents.</param>
public sealed record SupplierDossier(string Country, ComplianceSummaryDto Summary, IReadOnlyList<ComplianceOverrideDto> Overrides, IReadOnlyList<DossierRowDto> Rows);
