// <copyright file="GetScannerProfileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Reads a scanner profile ("GET /api/v1/wms/scanner-profiles/{id}").
/// </summary>
/// <param name="ScannerProfileId">The profile.</param>
public sealed record GetScannerProfileQuery(Guid ScannerProfileId) : IQuery<ScannerProfileDto>;
