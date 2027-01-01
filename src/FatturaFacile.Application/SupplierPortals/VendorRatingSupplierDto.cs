// <copyright file="VendorRatingSupplierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The supplier of a scorecard.</summary>
/// <param name="Id">The supplier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Status">The status.</param>
/// <param name="QualificationStatus">The qualification.</param>
public sealed record VendorRatingSupplierDto(Guid Id, string Code, string Name, string Status, string QualificationStatus);
