// <copyright file="ExportRopaRegistryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Exports the processing activity register ("GET /api/v1/privacy/ropa/export").
/// </summary>
/// <param name="Format">The format, "pdf" (default) or "xlsx".</param>
public sealed record ExportRopaRegistryQuery(string? Format) : IQuery<RopaExportFile>;
