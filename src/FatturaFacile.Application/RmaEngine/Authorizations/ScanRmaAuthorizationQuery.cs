// <copyright file="ScanRmaAuthorizationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// Resolves a scanned RMA barcode or tracking number to its return ("GET /api/v1/rma-engine/scan/{barcode}", mobile scanner).
/// </summary>
/// <param name="Barcode">The scanned RMA number or tracking number.</param>
public sealed record ScanRmaAuthorizationQuery(string Barcode) : IQuery<RmaAuthorizationDto>;
