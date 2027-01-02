// <copyright file="SupplierComplianceCountersDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The documents of the supplier by state.</summary>
/// <param name="Expiring">Expiring soon.</param>
/// <param name="Expired">Expired.</param>
/// <param name="Missing">Never sent.</param>
/// <param name="PendingVerification">Waiting for review.</param>
public sealed record SupplierComplianceCountersDto(int Expiring, int Expired, int Missing, int PendingVerification);
