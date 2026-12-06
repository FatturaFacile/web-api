// <copyright file="SrmSuppliersDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// The supplier figures of the SRM dashboard.
/// </summary>
/// <param name="ByQualification">The number of suppliers per qualification status.</param>
/// <param name="ExpiringDocuments">The documents that expire in the next 30 days.</param>
/// <param name="ExpiredDocuments">The documents that already expired.</param>
public sealed record SrmSuppliersDto(IReadOnlyDictionary<string, int> ByQualification, int ExpiringDocuments, int ExpiredDocuments);
