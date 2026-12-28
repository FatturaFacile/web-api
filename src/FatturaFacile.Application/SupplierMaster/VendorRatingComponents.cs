// <copyright file="VendorRatingComponents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The four components of the rating, each from 0 to 100.</summary>
/// <param name="Otif">On time and in full.</param>
/// <param name="Quality">Good quantity over received.</param>
/// <param name="Price">Invoiced price against the ordered price.</param>
/// <param name="Compliance">Certificates and ESG.</param>
public sealed record VendorRatingComponents(decimal? Otif, decimal? Quality, decimal? Price, decimal? Compliance);
