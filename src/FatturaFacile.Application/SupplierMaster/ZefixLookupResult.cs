// <copyright file="ZefixLookupResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The result of a Zefix lookup.</summary>
/// <param name="Status">invalid_uid, unavailable, not_found or ok.</param>
/// <param name="FormalValid">Whether the UID is well formed.</param>
/// <param name="Company">The first company.</param>
/// <param name="Candidates">The companies.</param>
/// <param name="Source">The source.</param>
public sealed record ZefixLookupResult(string Status, bool FormalValid, RegistryCompany? Company, IReadOnlyList<RegistryCompany> Candidates, string Source = "zefix");
