// <copyright file="GetAuditExportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AuditLedger.Exports;

/// <summary>
/// Reads the status of an export package.
/// </summary>
/// <param name="Id">The id of the export (a UUID; any other text is an export that does not exist).</param>
public sealed record GetAuditExportQuery(string Id) : IQuery<AuditExportDto>;
