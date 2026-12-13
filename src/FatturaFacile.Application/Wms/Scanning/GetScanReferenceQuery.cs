// <copyright file="GetScanReferenceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Reads the scanning reference data.
/// </summary>
public sealed record GetScanReferenceQuery : IQuery<ScanReferenceDto>;
