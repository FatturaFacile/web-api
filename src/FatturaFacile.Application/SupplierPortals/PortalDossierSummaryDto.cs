// <copyright file="PortalDossierSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The numbers of the dossier a supplier sees.</summary>
/// <param name="CompletenessPercent">The completeness.</param>
/// <param name="RequiredCount">Required documents.</param>
/// <param name="ApprovedCount">Approved required documents.</param>
/// <param name="WarningCount">Open points that do not block.</param>
public sealed record PortalDossierSummaryDto(string? CompletenessPercent, int RequiredCount, int ApprovedCount, int WarningCount);
