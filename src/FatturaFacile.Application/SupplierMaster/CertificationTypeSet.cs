// <copyright file="CertificationTypeSet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The certificate types of a country.</summary>
/// <param name="Required">The types a supplier must hold.</param>
/// <param name="Optional">The types that are only tracked.</param>
public sealed record CertificationTypeSet(IReadOnlyList<string> Required, IReadOnlyList<string> Optional);
