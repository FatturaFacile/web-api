// <copyright file="PortalDossierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The dossier a supplier sees: no overrides and no review notes.</summary>
/// <param name="Supplier">The supplier.</param>
/// <param name="Summary">The numbers.</param>
/// <param name="BlockedOrdersWarning">The warning.</param>
/// <param name="Rows">The required documents.</param>
public sealed record PortalDossierDto(PortalDossierSupplierDto Supplier, PortalDossierSummaryDto Summary, PortalBlockedWarningDto BlockedOrdersWarning, IReadOnlyList<DossierRowDto> Rows);
