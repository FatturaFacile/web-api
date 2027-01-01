// <copyright file="PortalDossierSupplierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The supplier of its own dossier.</summary>
/// <param name="Id">The supplier.</param>
/// <param name="CompanyName">The company.</param>
/// <param name="Country">The country.</param>
public sealed record PortalDossierSupplierDto(Guid Id, string CompanyName, string Country);
