// <copyright file="SupplierPortalClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The origin of a supplier request.</summary>
/// <param name="IpAddress">The client address.</param>
/// <param name="UserAgent">The client agent.</param>
public sealed record SupplierPortalClient(string? IpAddress, string? UserAgent);
