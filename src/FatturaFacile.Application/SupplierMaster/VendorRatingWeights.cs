// <copyright file="VendorRatingWeights.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The weights of the components.</summary>
/// <param name="Otif">On time and in full.</param>
/// <param name="Quality">Quality.</param>
/// <param name="Price">Price.</param>
/// <param name="Compliance">Compliance.</param>
public sealed record VendorRatingWeights(int Otif, int Quality, int Price, int Compliance);
