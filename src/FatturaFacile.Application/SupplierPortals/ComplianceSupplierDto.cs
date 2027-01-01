// <copyright file="ComplianceSupplierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The supplier of a dossier.</summary>
/// <param name="Id">The supplier.</param>
/// <param name="CompanyName">The company.</param>
/// <param name="Country">The country.</param>
/// <param name="QualificationStatus">The qualification.</param>
public sealed record ComplianceSupplierDto(Guid Id, string CompanyName, string Country, string? QualificationStatus);
